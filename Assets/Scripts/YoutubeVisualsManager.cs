using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class YoutubeVisualsManager : MonoBehaviour
{
    [Header("Images of pedals")]
    [SerializeField] private DriveController driveController;
    public GameObject accelerateImage;
    public GameObject decelerateImage;
    public GameObject brakingImage;
    public GameObject releaseBrakeImage;

    [Header("Handling speed variables")]
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI deccelerateMetersText;
    public TextMeshProUGUI brakeMetersText;

    private float SpeedKmh;
    private bool started = false;
    private bool releasedAccelerator = false;
    private float timer = 0f;

    private void Awake()
    {
        if (driveController == null)
        {
            driveController = FindFirstObjectByType<DriveController>();
        }
    }

    private void Start()
    {
        ResetImages();
    }

    private void Update()
    {
        UpdateTimer();
    }

    private void FixedUpdate()
    {
        UpdateSpeed();
        UpdateDecelerationText();
    }

    private void OnEnable()
    {
        if (driveController == null) return;

        driveController.OnAccelerated += Accelerate;
        driveController.OnDecelerated += Decelerate;
        driveController.OnBraked += Brake;
        driveController.OnBrakeReleased += ReleaseBrake;
    }

    private void OnDisable()
    {
        if (driveController == null) return;

        driveController.OnAccelerated -= Accelerate;
        driveController.OnDecelerated -= Decelerate;
        driveController.OnBraked -= Brake;
        driveController.OnBrakeReleased -= ReleaseBrake;
    }

    private void ResetImages()
    {
        accelerateImage.SetActive(false);
        decelerateImage.SetActive(true);

        brakingImage.SetActive(false);
        releaseBrakeImage.SetActive(true);
    }

    public void Accelerate()
    {
        started = true;
        accelerateImage.SetActive(true);
        decelerateImage.SetActive(false);
    }

    public void Decelerate()
    {
        releasedAccelerator = true;
        accelerateImage.SetActive(false);
        decelerateImage.SetActive(true);
    }

    public void Brake()
    {
        brakingImage.SetActive(true);
        releaseBrakeImage.SetActive(false);
    }

    public void ReleaseBrake()
    {
        brakingImage.SetActive(false);
        releaseBrakeImage.SetActive(true);
    }

    private void UpdateTimer()
    {
        if (started)
        {
            timer += Time.deltaTime;
            timeText.text = $"Tiempo: {timer:F1} s";
        }
    }

    private void UpdateSpeed()
    {
        // Update the speed text with the current speed in km/h
        SpeedKmh = DriveController.forwardSpeed * 3.6f; // Convert to km/h
        speedText.text = $"Velocidad: {SpeedKmh:F1} km/h";
    }

    private void UpdateDecelerationText()
    {
        if (started && releasedAccelerator)
        {
            float decelerateDistance = DriveController.forwardSpeed * timer;
            deccelerateMetersText.text = $"Distancia de desaceleración: {decelerateDistance:F1} mts";
        }
    }
}
