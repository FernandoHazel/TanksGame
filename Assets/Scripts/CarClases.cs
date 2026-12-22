using JetBrains.Annotations;
using System;
using UnityEngine;
using System.Collections.Generic;
using TMPro;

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

public enum SurfaceType
{
    Unknown,
    Asphalt,
    WetAspalt,
    Sand,
    Snow,
    Grass
}

[Serializable]
public class Wheel
{
    public GameObject wheelModel;
    public WheelCollider wheelCollider;
    public Axel axel;
    public SurfaceType surfaceType;
    public GameObject debugText;
    public TrailRenderer trailRenderer;

    public void SetSurfaceType(SurfaceType newSurfaceType)
    {
        this.surfaceType = newSurfaceType;
    }

    public void SetDebugText(string text)
    {
        if (debugText != null)
        {
            TextMeshPro textMesh = debugText.GetComponent<TextMeshPro>();
            if (textMesh != null)
            {
                textMesh.text = text;
            }
        }
    }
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

    public void ApplyToWheelCollider(Wheel wheel)
    {
        ApplyToWheelCollider(wheel.wheelCollider);
    }

    public static WheelColliderSettings UnityDefault => new WheelColliderSettings
    {
        mass = 20f,
        radius = 0.5f,
        wheelDampingRate = 0.25f,
        suspensionDistance = 0.3f,
        forceAppPointDistance = 0f,
        center = Vector3.zero,
        suspensionSettings = WheelSuspensionSettings.UnityDefault,
        forwardFriction = FrictionSettings.UnityDefaultForward,
        sidewaysFriction = FrictionSettings.UnityDefaultSideways
    };
}

[Serializable]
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

    public static WheelSuspensionSettings UnityDefault => new WheelSuspensionSettings
    {
        spring = 35000f,
        damper = 4500f,
        targetPosition = 0.5f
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

    public static FrictionSettings UnityDefaultForward => new FrictionSettings
    {
        extremumSlip = 0.4f,
        extremumValue = 1f,
        asymptoteSlip = 0.8f,
        asymptoteValue = 0.5f,
        stiffness = 1f
    };

    public static FrictionSettings UnityDefaultSideways => new FrictionSettings
    {
        extremumSlip = 0.2f,
        extremumValue = 1f,
        asymptoteSlip = 0.5f,
        asymptoteValue = 0.75f,
        stiffness = 1f
    };

}