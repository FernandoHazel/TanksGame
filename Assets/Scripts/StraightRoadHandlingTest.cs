using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static DriveController;


public class StraightRoadHandlingTest : MonoBehaviour
{
    [Header("Images of pedals and steering wheel")]
    public GameObject steeringWheelImage;
    public GameObject accelerateImage;
    public GameObject decelerateImage;
    public GameObject brakingImage;
    public GameObject releaseBrakeImage;
    public float maxSteeringWheelAngle = 180f;
    public float steeringWheelSmoothSpeed = 10f;

    [Header("Handling speed variables")]
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI deccelerateMetersText;
    public TextMeshProUGUI brakeMetersText;
    public TextMeshProUGUI brakeInputText;
    public TextMeshProUGUI accelerationInputText;

    private DriveController driveController;
    private bool started = false;
    private bool measuringDeceleration = false;
    private float decelerationDistance = 0f;
    private Vector3 lastDecelerationPosition;
    private bool measuringBrake = false;
    private float brakeDistance = 0f;
    private Vector3 lastBrakePosition;
    private float timer = 0f;
    private float accelerateInput;
    private float brakeInput;

    // Steering variables
    PlayerControls controls;
    Vector2 move;
    private float currentSteeringWheelAngle;

    private void Awake()
    {
        controls = new PlayerControls();

        if (driveController == null)
        {
            driveController = FindFirstObjectByType<DriveController>();
        }

        // Set up input callbacks for steering
        controls.Player.Move.performed += ctx => move =
    ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => move = Vector2.zero;

        // Set up input callbacks for acceleration and braking
        controls.Player.Accelerate.performed += ctx => accelerateInput = ctx.ReadValue<float>();
        controls.Player.Accelerate.canceled += ctx => accelerateInput = 0f;
        controls.Player.Brake.performed += ctx => brakeInput = ctx.ReadValue<float>();
        controls.Player.Brake.canceled += ctx => brakeInput = 0f;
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
        UpdateBrakeText();
        Steer();
        UpdateAccelerationBrakeTexts();
    }

    private void OnEnable()
    {
        if (driveController == null) return;
        controls.Player.Enable();

        driveController.OnAccelerated += Accelerate;
        driveController.OnAcceleratorReleased += ReleaseAccelerator;
        driveController.OnBraked += Brake;
        driveController.OnBrakeReleased += ReleaseBrake;
    }

    private void OnDisable()
    {
        if (driveController == null) return;
        controls.Player.Disable();

        driveController.OnAccelerated -= Accelerate;
        driveController.OnAcceleratorReleased -= ReleaseAccelerator;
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
        measuringDeceleration = false;
        measuringBrake = false;
        accelerateImage.SetActive(true);
        decelerateImage.SetActive(false);
    }

    public void ReleaseAccelerator()
    {
        accelerateImage.SetActive(false);
        decelerateImage.SetActive(true);
        StartDecelerationMeasurement();
    }

    public void Brake()
    {
        measuringDeceleration = false;
        brakingImage.SetActive(true);
        releaseBrakeImage.SetActive(false);
        StartBrakeMeasurement();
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
        speedText.text = $"Velocidad: {driveController.speedKmh:F1} km/h";
    }

    private void UpdateAccelerationBrakeTexts()
    {
        if (brakeInputText == null || accelerationInputText == null) return;
        // Update the brake input text
        brakeInputText.text = $"Input de freno: {brakeInput:F2}";
        // Update the acceleration input text
        accelerationInputText.text = $"Input de aceleración: {accelerateInput:F2}";
    }

    private void StartDecelerationMeasurement()
    {
        if (driveController == null) return;

        measuringDeceleration = true;
        decelerationDistance = 0f;
        lastDecelerationPosition = driveController.transform.position;
        deccelerateMetersText.text = "Distancia de desaceleración: 0.0 m";
    }

    private void UpdateDecelerationText()
    {
        if (!measuringDeceleration || driveController == null) return;

        Vector3 currentPosition = driveController.transform.position;
        decelerationDistance += Vector3.Distance(currentPosition, lastDecelerationPosition);
        lastDecelerationPosition = currentPosition;

        deccelerateMetersText.text = $"Distancia de desaceleración: {decelerationDistance:F1} m";

        // Stop measuring when the car is effectively stopped
        if (Mathf.Abs(driveController.speedKmh) <= 0.1f)
        {
            measuringDeceleration = false;
        }
    }

    private void StartBrakeMeasurement()
    {
        if (driveController == null) return;

        measuringBrake = true;
        brakeDistance = 0f;
        lastBrakePosition = driveController.transform.position;
        brakeMetersText.text = "Distancia de frenado: 0.0 m";
    }

    private void UpdateBrakeText()
    {
        if (!measuringBrake || driveController == null) return;

        Vector3 currentPosition = driveController.transform.position;
        brakeDistance += Vector3.Distance(currentPosition, lastBrakePosition);
        lastBrakePosition = currentPosition;

        brakeMetersText.text = $"Distancia de frenado: {brakeDistance:F1} m";

        // Stop measuring when the car is effectively stopped
        if (Mathf.Abs(driveController.speedKmh) <= 0.1f)
        {
            measuringBrake = false;
        }
    }

    private void Steer()
    {
        if (steeringWheelImage == null) return;

        // UI steering wheel follows player input (move.x is -1..1).
        float targetAngle = -move.x * maxSteeringWheelAngle;
        float t = 1f - Mathf.Exp(-steeringWheelSmoothSpeed * Time.fixedDeltaTime);
        currentSteeringWheelAngle = Mathf.Lerp(currentSteeringWheelAngle, targetAngle, t);
        steeringWheelImage.transform.localRotation = Quaternion.Euler(0f, 0f, currentSteeringWheelAngle);
    }
}
