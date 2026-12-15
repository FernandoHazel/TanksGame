using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class DriveAudioManager : MonoBehaviour
{
    private DriveController driveController;
    [SerializeField] private AudioSource engineAudioSource;
    [SerializeField] private AudioSource tiresAudioSource;
    [SerializeField] private AudioClip engineStartClip;
    [SerializeField] private AudioClip engineIdleClip;
    [FormerlySerializedAs("BrakeClip")]
    [SerializeField] private AudioClip brakeClip;

    [Header("RPM / Pitch simulation")]
    [SerializeField] private float idleRpm = 0.2f;
    [SerializeField] private float maxSpeedKmh = 120f;
    [SerializeField] private float rpmRiseSpeed = 2f;
    [SerializeField] private float rpmFallSpeed = 1.2f;
    [SerializeField] private float minPitch = 0.8f;
    [SerializeField] private float maxPitch = 1.8f;
    [SerializeField] private float minVolume = 0.2f;
    [SerializeField] private float maxVolume = 1f;

    [Header("Brake SFX")]
    [SerializeField] private float minSpeedToBrake = 5f;
    [SerializeField] private float brakeVolume = 1f;
    [SerializeField] private float brakeFadeOutDuration = 0.15f;

    private float currentRpm;
    private bool isAccelerating;
    private bool engineRunning;
    private Coroutine brakeFadeCoroutine;

    private void Awake()
    {
        if (driveController == null)
        {
            driveController = FindFirstObjectByType<DriveController>();
        }
    }

    private void OnEnable()
    {
        if (driveController == null) return;

        driveController.OnAccelerated += Accelerate;
        driveController.OnAcceleratorReleased += ReleaseAccelerator;
        driveController.OnBraked += Brake;
        driveController.OnBrakeReleased += ReleaseBrake;
    }

    private void OnDisable()
    {
        if (driveController == null) return;

        driveController.OnAccelerated -= Accelerate;
        driveController.OnAcceleratorReleased -= ReleaseAccelerator;
        driveController.OnBraked -= Brake;
        driveController.OnBrakeReleased -= ReleaseBrake;
    }

    private IEnumerator Start()
    {
        if (engineAudioSource == null) yield break;

        // Play the engine start sound if it exists
        if (engineStartClip != null)
        {
            engineAudioSource.clip = engineStartClip;
            engineAudioSource.loop = false;
            engineAudioSource.Play();
            yield return new WaitForSeconds(Mathf.Max(0f, engineStartClip.length - 2f));
        }

        if (engineIdleClip != null)
        {
            engineAudioSource.clip = engineIdleClip;
            engineAudioSource.loop = true;
            engineAudioSource.Play();
        }

        currentRpm = idleRpm;
        engineRunning = true;
        ApplyEngineSound();
    }

    private void Update()
    {
        if (!engineRunning || engineAudioSource == null) return;

        UpdateRpm();
        ApplyEngineSound();
    }

    private void UpdateRpm()
    {
        float speedFactor = Mathf.Clamp01(Mathf.Abs(driveController.speedKmh) / maxSpeedKmh);

        // Simulated RPM: only rev up while throttle is pressed.
        float targetRpm = idleRpm;
        if (isAccelerating)
        {
            targetRpm = Mathf.Clamp01(Mathf.Max(idleRpm, speedFactor + 0.15f));
        }

        float rpmSpeed = targetRpm > currentRpm ? rpmRiseSpeed : rpmFallSpeed;
        currentRpm = Mathf.MoveTowards(currentRpm, targetRpm, rpmSpeed * Time.deltaTime);
    }

    private void ApplyEngineSound()
    {
        engineAudioSource.pitch = Mathf.Lerp(minPitch, maxPitch, currentRpm);
        engineAudioSource.volume = Mathf.Lerp(minVolume, maxVolume, currentRpm);
    }

    private void Accelerate()
    {
        isAccelerating = true;
    }

    private void ReleaseAccelerator()
    {
        isAccelerating = false;
    }

    private void Brake()
    {
        if (tiresAudioSource == null || brakeClip == null) return;
        // Only fade out if the car is moving fast enough to avoid abrupt sound cut-off
        if (Mathf.Abs(driveController.speedKmh) < minSpeedToBrake) return; 

        if (brakeFadeCoroutine != null)
        {
            StopCoroutine(brakeFadeCoroutine);
            brakeFadeCoroutine = null;
        }

        tiresAudioSource.clip = brakeClip;
        tiresAudioSource.loop = true;
        tiresAudioSource.volume = brakeVolume;

        if (!tiresAudioSource.isPlaying)
        {
            tiresAudioSource.Play();
        }
    }

    private void ReleaseBrake()
    {
        if (tiresAudioSource == null) return;
        if (!tiresAudioSource.isPlaying || tiresAudioSource.clip != brakeClip) return;

        if (brakeFadeCoroutine != null)
        {
            StopCoroutine(brakeFadeCoroutine);
        }

        brakeFadeCoroutine = StartCoroutine(FadeOutBrake());
    }

    private IEnumerator FadeOutBrake()
    {
        float startVolume = tiresAudioSource.volume;
        float fadeDuration = Mathf.Max(0.01f, brakeFadeOutDuration);
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            tiresAudioSource.volume = Mathf.Lerp(startVolume, 0f, t);
            yield return null;
        }

        tiresAudioSource.Stop();
        tiresAudioSource.volume = brakeVolume;
        brakeFadeCoroutine = null;
    }
}
