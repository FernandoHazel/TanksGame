using JetBrains.Annotations;
using System;
using UnityEngine;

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

[Serializable]
public struct Wheel
{
    public GameObject wheelModel;
    public WheelCollider wheelCollider;
    public Axel axel;
}

[Serializable]
public struct WheelColliderSettings
{
    public float mass;
    public float radius;
    public float wheelDampingRate;
    public float suspensionDistance;
    public float forceAppPointDistance;
    public Vector3 center;

    public WheelSuspensionSettings suspensionSettings;

    public FrictionSettings forwardFriction;

    public FrictionSettings sidewaysFriction;

    public void ApplyToWheelCollider(WheelCollider wheelCollider)
    {
        wheelCollider.mass = mass;
        wheelCollider.radius = radius;
        wheelCollider.wheelDampingRate = wheelDampingRate;
        wheelCollider.suspensionDistance = suspensionDistance;
        wheelCollider.forceAppPointDistance = forceAppPointDistance;
        wheelCollider.center = center;
        wheelCollider.suspensionSpring = suspensionSettings.ToJointSpring();
        wheelCollider.forwardFriction = forwardFriction.ToCurve();
        wheelCollider.sidewaysFriction = sidewaysFriction.ToCurve();
    }
}

public struct WheelSuspensionSettings
{
    public float spring;
    public float damper;
    public float targetPosition;

    public JointSpring ToJointSpring() => new JointSpring
    {
        spring = spring,
        damper = damper,
        targetPosition = targetPosition
    };
}

[Serializable]
public struct FrictionSettings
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