using UnityEngine;

public class YoutubeVisualsManager : MonoBehaviour
{
    [Header("TEMP: For testing or youtube video, remove later")]
    [SerializeField] private DriveController driveController;
    public GameObject accelerateImage;
    public GameObject decelerateImage;
    public GameObject brakingImage;
    public GameObject releaseBrakeImage;

    private void Awake()
    {
        if (driveController == null)
        {
            driveController = FindFirstObjectByType<DriveController>();
        }
    }

    private void Start()
    {
        Decelerate();
        ReleaseBrake();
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

    public void Accelerate()
    {
        accelerateImage.SetActive(true);
        decelerateImage.SetActive(false);
    }

    public void Decelerate()
    {
        accelerateImage.SetActive(false);
        decelerateImage.SetActive(true);
    }
}
