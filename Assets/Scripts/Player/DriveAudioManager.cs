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
    [SerializeField] private float[] gearMaxSpeedsKmh = { 25f, 45f, 70f, 100f, 130f };
    [SerializeField] [Range(0f, 1f)] private float shiftDropRpm = 0.6f;
    [SerializeField] private float downshiftHysteresisKmh = 5f;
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
    private int currentGear;
    private Coroutine brakeFadeCoroutine;

    public bool isDrifting { get; private set; }

    private void Awake()
    {
        if (driveController == null)
        {
            driveController = GetComponent<DriveController>();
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
        StopBrakeAtLowSpeed();
    }

    private void UpdateRpm()
    {
        float speedKmh = Mathf.Abs(driveController.speedKmh);
        if (gearMaxSpeedsKmh == null || gearMaxSpeedsKmh.Length == 0)
        {
            currentRpm = Mathf.MoveTowards(currentRpm, idleRpm, rpmFallSpeed * Time.deltaTime);
            return;
        }

        UpdateGear(speedKmh);

        // Simulated RPM: revs rise with speed inside the current gear and drop on upshift.
        float targetRpm = idleRpm;
        if (isAccelerating)
        {
            float gearMinKmh = currentGear == 0 ? 0f : gearMaxSpeedsKmh[currentGear - 1];
            float gearMaxKmh = Mathf.Max(gearMinKmh + 0.1f, gearMaxSpeedsKmh[currentGear]);
            float gearProgress = Mathf.InverseLerp(gearMinKmh, gearMaxKmh, speedKmh);
            float rpmAtGearStart = currentGear == 0 ? idleRpm : Mathf.Max(idleRpm, shiftDropRpm);
            targetRpm = Mathf.Lerp(rpmAtGearStart, 1f, gearProgress);
        }
        else if (speedKmh < 5f)
        {
            currentGear = 0;
        }

        float rpmSpeed = targetRpm > currentRpm ? rpmRiseSpeed : rpmFallSpeed;
        currentRpm = Mathf.MoveTowards(currentRpm, targetRpm, rpmSpeed * Time.deltaTime);
    }

    private void UpdateGear(float speedKmh)
    {
        while (currentGear < gearMaxSpeedsKmh.Length - 1 && speedKmh >= gearMaxSpeedsKmh[currentGear])
        {
            currentGear++;
        }

        while (currentGear > 0 && speedKmh < gearMaxSpeedsKmh[currentGear - 1] - downshiftHysteresisKmh)
        {
            currentGear--;
        }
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
        StopBrakeAtLowSpeed();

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
            isDrifting = true;
            tiresAudioSource.Play();
        }
    }

    private void ReleaseBrake()
    {
        isDrifting = false;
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

    private void StopBrakeAtLowSpeed()
    {
        if (driveController == null) return;
        if (Mathf.Abs(driveController.speedKmh) < minSpeedToBrake)
        {
            ReleaseBrake();
            return;
        }
    }
}
