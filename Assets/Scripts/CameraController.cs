using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float moveSmoothness;
    public float rotSmoothness;

    public Vector3 moveOffset;
    public Vector3 rotOffset;

    public Transform cameraAimPoint;

    private void Awake()
    {
        if (cameraAimPoint == null)
            cameraAimPoint = FindFirstObjectByType<CameraAimPointController>().transform;
    }

    private void FixedUpdate()
    {
        if (cameraAimPoint == null) return;
        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        Vector3 targetPos = new Vector3();
        targetPos = cameraAimPoint.TransformPoint(moveOffset);

        transform.position = Vector3.Lerp(transform.position, targetPos, moveSmoothness * Time.deltaTime);
    }

    private void HandleRotation()
    {
        var direction = cameraAimPoint.position - transform.position;
        var rotation = new Quaternion();

        rotation = Quaternion.LookRotation(direction + rotOffset, Vector3.up);

        transform.rotation = Quaternion.Lerp(transform.rotation, rotation, rotSmoothness * Time.deltaTime);
    }
}
