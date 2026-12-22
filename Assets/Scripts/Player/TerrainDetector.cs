using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class manage the properties of the wheels according to the terrain
/// </summary>

public class TerrainDetector : MonoBehaviour
{
    [Header("Wheels Settings for surface type")]
    public WheelColliderSettings asphaltWheelColliderSettings;
    public WheelColliderSettings wetAsphaltWheelColliderSettings;
    public WheelColliderSettings grassWheelColliderSettings;
    public WheelColliderSettings sandWheelColliderSettings;
    public WheelColliderSettings snowWheelColliderSettings;

    private DriveController driveController;
    private List<Wheel> wheels;

    private void Awake()
    {
        driveController = GetComponent<DriveController>();
        if (driveController == null)
        {
            Debug.LogError("DriveController component not found on the GameObject.");
            return;
        }
        wheels = driveController.wheels;
    }

    private void Update()
    {
        setupWheelPhysics();
    }

    private void setupWheelPhysics()
    {
        // Loop through each wheel and apply the appropriate WheelColliderSettings based on the surface type
        foreach (var wheel in wheels)
        {
            SurfaceType surfaceType = GetSurfaceForThisWheel(wheel);
            wheel.SetSurfaceType(surfaceType); // Wheel is a struct, so we need to set the surface type using the method provided
            UpdateWheelText(wheel, surfaceType);
            WheelColliderSettings wheelColliderSettings = GetWheelColliderSettings(surfaceType);
            wheelColliderSettings.ApplyToWheelCollider(wheel);
        }
        
    }
    private SurfaceType GetSurfaceForThisWheel(Wheel wheel)
    {
        if (wheel.wheelCollider.GetGroundHit(out WheelHit hit))
        {
            if (hit.collider.CompareTag("Asphalt")) return SurfaceType.Asphalt;
            if (hit.collider.CompareTag("WetAsphalt")) return SurfaceType.WetAspalt;
            if (hit.collider.CompareTag("Grass")) return SurfaceType.Grass;
            if (hit.collider.CompareTag("Sand")) return SurfaceType.Sand;
            if (hit.collider.CompareTag("Snow")) return SurfaceType.Snow;
        }
        return SurfaceType.Unknown;
    }

    private WheelColliderSettings GetWheelColliderSettings(SurfaceType surfaceType)
    {
        switch (surfaceType)
        {
            case SurfaceType.Asphalt:
                return asphaltWheelColliderSettings;
            case SurfaceType.WetAspalt:
                return wetAsphaltWheelColliderSettings;
            case SurfaceType.Grass:
                return grassWheelColliderSettings;
            case SurfaceType.Sand:
                return sandWheelColliderSettings;
            case SurfaceType.Snow:
                return snowWheelColliderSettings;
            default:
                return asphaltWheelColliderSettings;
        }
    }

    private void UpdateWheelText(Wheel wheel, SurfaceType surfaceType)
    {
        switch (surfaceType)
        {
            case SurfaceType.Asphalt:
                wheel.SetDebugText("Asfalto");
                break;
            case SurfaceType.WetAspalt:
                wheel.SetDebugText("Asfalto Mojado");
                break;
            case SurfaceType.Grass:
                wheel.SetDebugText("Pasto");
                break;
            case SurfaceType.Sand:
                wheel.SetDebugText("Arena");
                break;
            case SurfaceType.Snow:
                wheel.SetDebugText("Nieve");
                break;
            default:
                wheel.SetDebugText("Desconocido");
                break;
        }
    }
}
