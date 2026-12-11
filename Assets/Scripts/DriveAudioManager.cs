using System.Collections;
using UnityEngine;

public class DriveAudioManager : MonoBehaviour
{
    [SerializeField]
    private DriveController driveController;
    [SerializeField]
    private AudioSource engineAudioSource;
    [SerializeField]
    private AudioClip engineStartClip;
    [SerializeField]
    private AudioClip engineIdleClip;

    [Header("RPM / Pitch simulation")]
    [SerializeField] private float idleRpm = 0.2f;
    [SerializeField] private float maxSpeedKmh = 120f;
    [SerializeField] private float rpmRiseSpeed = 2f;
    [SerializeField] private float rpmFallSpeed = 1.2f;
    [SerializeField] private float minPitch = 0.8f;
    [SerializeField] private float maxPitch = 1.8f;
    [SerializeField] private float minVolume = 0.2f;
    [SerializeField] private float maxVolume = 1f;

    private float currentRpm;
    private bool isAccelerating;
    private bool engineRunning;

    private void Awake()
    {
        if (driveController == null)
        {
            driveController = FindFirstObjectByType<DriveController>();
        }

        if (engineAudioSource == null)
        {
            engineAudioSource = GetComponent<AudioSource>();
        }
    }

    private void OnEnable()
    {
        if (driveController == null) return;

        driveController.OnAccelerated += Accelerate;
        driveController.OnAcceleratorReleased += ReleaseAccelerator;
    }

    private void OnDisable()
    {
        if (driveController == null) return;

        driveController.OnAccelerated -= Accelerate;
        driveController.OnAcceleratorReleased -= ReleaseAccelerator;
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
            yield return new WaitForSeconds(Mathf.Max(0f, engineStartClip.length - 1.8f));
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
        float speedFactor = Mathf.Clamp01(Mathf.Abs(DriveController.speedKmh) / maxSpeedKmh);

        // Simulated RPM: follows speed, keeps an idle baseline, and reacts a bit to throttle.
        float targetRpm = Mathf.Max(idleRpm, speedFactor);
        if (isAccelerating)
        {
            targetRpm = Mathf.Clamp01(Mathf.Max(targetRpm, speedFactor + 0.15f));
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
}
