using System;
using System.Collections.Generic;
using UnityEngine;
using static DriveController;

public class DriveController : MonoBehaviour
{
    // FWD: Only apply motor torque to the front wheels for a front-wheel drive car (normal cars)
    // RWD: Only apply motor torque to the rear wheels for a rear-wheel drive car (sports cars, this allow drifting)
    // AWD: Apply motor torque to all wheels for an all-wheel drive car (off-road vehicles, SUVs)
    public enum DriveType
    {
        FWD,
        RWD,
        AWD
    }
    public enum Axel
    {
        Front,
        Rear
    }

    [Serializable] public struct Wheel
    {
        public GameObject wheelModel;
        public WheelCollider wheelCollider;
        public Axel axel;
    }

    [Serializable] public struct FrictionSettings
    {
        public float extremumSlip;
        public float extremumValue;
        public float asymptoteSlip;
        public float asymptoteValue;
        public float stiffness;

        public WheelFrictionCurve ToCurve() => new WheelFrictionCurve
        {
            extremumSlip = extremumSlip,
            extremumValue = extremumValue,
            asymptoteSlip = asymptoteSlip,
            asymptoteValue = asymptoteValue,
            stiffness = stiffness
        };
    }

    PlayerControls controls;
    Vector2 move;

    [Header("Engine Settings")]
    [Tooltip("FWD: Only apply motor torque to the front wheels for a front-wheel drive car (normal cars)\r\n RWD: Only apply motor torque to the rear wheels for a rear-wheel drive car (sports cars, this allow drifting)\r\n AWD: Apply motor torque to all wheels for an all-wheel drive car (off-road vehicles, SUVs)s")]
    public DriveType driveType = DriveType.RWD;
    public float rbMass = 1500f;
    public float maxAcceleration = 1500f;
    public float maxReverseAcceleration = 500f;
    [Tooltip("Maximum speed in km/h when driving in reverse")]
    public float maxReverseSpeed = 25f;
    public float brakeTorque = 1000f;
    [Tooltip("Simulated air resistance, assigned to Rigidbody.linearDamping")]
    public float linearDrag = 0.1f;
    [Tooltip("Soft brake torque applied when there is no input, multiplied by speed (km/h)")]
    public float coastBrakeTorque = 150f;
    [Tooltip("Maximum brake torque used while coasting")]
    public float maxCoastBrakeTorque = 800f;
    [Tooltip("Speed (km/h) below which the car is considered stopped")]
    public float stopSpeedThreshold = 0.5f;

    [Header("Steering settings")]
    public float turnSensitivity = 1f;
    public float maxSteerAngle = 30f;
    public float steerSpeed = 0.3f;
    public Vector3 centerOfMass;
    public List<Wheel> wheels;
    private float forwardSpeed;
    public float speedKmh { get; private set; }
    public float steerAngle { get; private set; }

    private Rigidbody carRb;
    private float accelerateInput;
    private float brakeInput;

    [Header("Wheels Friction curves")]
    public FrictionSettings forwardFriction = new FrictionSettings
    {
        extremumSlip = 0.4f,
        extremumValue = 1f,
        asymptoteSlip = 0.8f,
        asymptoteValue = 0.5f,
        stiffness = 1f
    };

    public FrictionSettings sidewaysFriction = new FrictionSettings
    {
        extremumSlip = 0.2f,
        extremumValue = 1f,
        asymptoteSlip = 0.5f,
        asymptoteValue = 0.75f,
        stiffness = 1f
    };

    public event Action OnAccelerated;
    public event Action OnAcceleratorReleased;
    public event Action OnBraked;
    public event Action OnBrakeReleased;

    private bool brakeVisualActive;
    private bool accelerateVisualActive;

    private void Awake()
    {
        controls = new PlayerControls();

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

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    private void Start()
    {
        carRb = GetComponent<Rigidbody>();
        carRb.centerOfMass = centerOfMass;
        carRb.mass = rbMass;
        carRb.linearDamping = linearDrag;
        setupWheelPhysics();
    }

    private void Update()
    {
        AnimateWheels();
    }

    private void FixedUpdate()
    {
        UpdateDrive();
        Steer();
    }

    private void setupWheelPhysics()
    {
        foreach (var wheel in wheels)
        {
            wheel.wheelCollider.forwardFriction = forwardFriction.ToCurve();
            wheel.wheelCollider.sidewaysFriction = sidewaysFriction.ToCurve();

        }
    }

    private void UpdateDrive()
    {
        if (wheels == null || wheels.Count == 0) return;

        // Get the speed in the forward direction of the car in m/s
        forwardSpeed = Vector3.Dot(carRb.linearVelocity, transform.forward);
        speedKmh = forwardSpeed * 3.6f; // Convert to km/h

        var isAccelerating = accelerateInput > 0.01f;
        var isBraking = brakeInput > 0.01f;


        if (isBraking && speedKmh > stopSpeedThreshold)
        {
            // Moving forward and braking: brake
            NotifyBrakeState(true);
            NotifyAccelerationState(false);
            SetDriveTorque(0f, brakeTorque * brakeInput);
        }
        else if (isBraking)
        {
            // Stopped or moving backward: reverse
            NotifyBrakeState(true);
            NotifyAccelerationState(false);

            // If the car is moving backward faster than the max reverse speed, stop applying reverse torque
            if (speedKmh < -maxReverseSpeed)
            {
                SetDriveTorque(0f, 0f);
            }
            else
            {
                SetDriveTorque(-maxReverseAcceleration * brakeInput, 0f);
            }
        }
        else if (isAccelerating)
        {
            // Accelerating: apply forward torque
            NotifyBrakeState(false);
            NotifyAccelerationState(true);
            SetDriveTorque(maxAcceleration * accelerateInput, 0f);
        }
        else if (Mathf.Abs(speedKmh) < stopSpeedThreshold)
        {
            // No input and nearly stopped: hold the car
            NotifyBrakeState(false);
            NotifyAccelerationState(false);
            SetDriveTorque(0f, coastBrakeTorque);
        }
        else
        {
            // No input: coast with soft braking
            NotifyBrakeState(false);
            NotifyAccelerationState(false);
            // Apply a dynamic brake torque based on the current speed, clamped to avoid excessive braking
            float dynamicCoastBrakeTorque = Mathf.Clamp(Mathf.Abs(speedKmh) * coastBrakeTorque, 0f, maxCoastBrakeTorque);
            SetDriveTorque(0f, dynamicCoastBrakeTorque);
        }
    }

    private void NotifyBrakeState(bool isBrakingNow)
    {
        if (brakeVisualActive == isBrakingNow) return;

        brakeVisualActive = isBrakingNow;
        if (isBrakingNow)
        {
            OnBraked?.Invoke();
        }
        else
        {
            OnBrakeReleased?.Invoke();
        }
    }

    private void NotifyAccelerationState(bool isAcceleratingNow)
    {
        if (accelerateVisualActive == isAcceleratingNow) return;

        accelerateVisualActive = isAcceleratingNow;
        if (isAcceleratingNow)
        {
            OnAccelerated?.Invoke();
        }
        else
        {
            OnAcceleratorReleased?.Invoke();
        }
    }

    private bool IsDriveWheel(Wheel wheel)
    {
        return driveType == DriveType.AWD
            || (driveType == DriveType.FWD && wheel.axel == Axel.Front)
            || (driveType == DriveType.RWD && wheel.axel == Axel.Rear);
    }

    private void SetDriveTorque(float torque, float brake)
    {
        foreach (var wheel in wheels)
        {
            wheel.wheelCollider.brakeTorque = brake;
            wheel.wheelCollider.motorTorque = IsDriveWheel(wheel) ? torque : 0f;
        }
    }

    private void Steer()
    {
        foreach (var wheel in wheels)
        {
            if (wheel.axel == Axel.Front)
            {
                steerAngle = move.x * turnSensitivity * maxSteerAngle;
                wheel.wheelCollider.steerAngle = Mathf.Lerp(wheel.wheelCollider.steerAngle, steerAngle, steerSpeed);
            }
        }
    }

    private void AnimateWheels()
    {
        foreach (var wheel in wheels)
        {
            Quaternion rot;
            Vector3 pos;
            wheel.wheelCollider.GetWorldPose(out pos, out rot);
            wheel.wheelModel.transform.position = pos;
            wheel.wheelModel.transform.rotation = rot;
        }
    }
}
