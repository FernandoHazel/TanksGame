using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class manage the properties of the wheels according to the terrain
/// </summary>

public class TerrainDetector : MonoBehaviour
{
    public enum SurfaceType { 
        Unknown, 
        Asphalt,
        Sand,
        Snow,
        Grass 
    }

    public SurfaceType currentSurfaceType { get; private set; } = SurfaceType.Unknown;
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

    private SurfaceType GetSurfaceFromCollider(Collider collider)
    {
        if (collider == null) return SurfaceType.Unknown;
        if (collider.CompareTag("Asphalt")) return SurfaceType.Asphalt;
        if (collider.CompareTag("Grass")) return SurfaceType.Grass;
        return SurfaceType.Unknown;
    }
}
