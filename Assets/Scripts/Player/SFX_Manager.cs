using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class SFX_Manager : MonoBehaviour
{
    [SerializeField] private Material AsphaltTrail;
    [SerializeField] private Material WetAsphaltTrail;
    [SerializeField] private Material SandTrail;
    [SerializeField] private Material SnowTrail;
    [SerializeField] private Material GrassTrail;
    private DriveAudioManager driveAudioManager;
    private DriveController driveController;

    private void Awake()
    {
        if (driveAudioManager == null)
        {
            driveAudioManager = GetComponent<DriveAudioManager>();
        }
        if (driveController == null)
        {
            driveController = GetComponent<DriveController>();
        }
    }

    private void Update()
    {
        if (driveAudioManager == null) return;
        if (driveAudioManager.isDrifting)
        {
            EnableTrails();
        }
        else
        {
            DisableTrails();
        }
    }

    private void EnableTrails()
    {
        foreach (var wheel in driveController.wheels)
        {
            if (wheel.trailRenderer != null)
            {
                wheel.trailRenderer.material = GetTrailMaterial(wheel.surfaceType) ?? wheel.trailRenderer.material;
                if (!wheel.trailRenderer.emitting)
                {
                    wheel.trailRenderer.emitting = true;
                }
            }
        }
    }

    private void DisableTrails()
    {
        foreach (var wheel in driveController.wheels)
        {
            if (wheel.trailRenderer != null && wheel.trailRenderer.emitting)
            {
                wheel.trailRenderer.emitting = false;
            }
        }
    }

    private Material GetTrailMaterial(SurfaceType surfaceType)
    {
        switch (surfaceType)
        {
            case SurfaceType.Asphalt:
                return AsphaltTrail;
            case SurfaceType.WetAspalt:
                return WetAsphaltTrail;
            case SurfaceType.Sand:
                return SandTrail;
            case SurfaceType.Snow:
                return SnowTrail;
            case SurfaceType.Grass:
                return GrassTrail;
            default:
                return null;
        }
    }
}