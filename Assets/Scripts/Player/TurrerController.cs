using UnityEngine;
using System.Collections;

public class TurrerController : MonoBehaviour
{
    PlayerControls controls;
    Vector2 aim;
    public float rotationSpeed = 80f;
    [Tooltip("Ángulo máximo que la torreta puede apuntar hacia arriba (grados).")]
    public float maxPitchUp = 20f;
    [Tooltip("Ángulo máximo que la torreta puede apuntar hacia abajo (grados).")]
    public float maxPitchDown = 10f;

    // Pitch acumulado (apuntado vertical) para poder limitarlo sin ambigüedad de eulerAngles.
    private float currentPitch = 0f;

    private void Awake()
    {
        // Aim the turret
        controls = new PlayerControls();
        controls.Player.Aim.performed += ctx => aim =
    ctx.ReadValue<Vector2>();
        controls.Player.Aim.canceled += ctx => aim = Vector2.zero;
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    void Update()
    {
        // Rotación en eje Y (izquierda/derecha): libre, sin límite.
        transform.Rotate(Vector3.up * aim.x * rotationSpeed * Time.deltaTime, Space.World);

        // Rotación en eje X (arriba/abajo): acumulada y limitada para que la torreta
        // no pueda girar indefinidamente. maxPitchUp/maxPitchDown definen el rango.
        float pitchDelta = -aim.y * rotationSpeed * Time.deltaTime;
        float newPitch = Mathf.Clamp(currentPitch + pitchDelta, -maxPitchUp, maxPitchDown);
        // Aplicamos solo la diferencia realmente permitida (respeta el clamp).
        transform.Rotate(Vector3.right * (newPitch - currentPitch), Space.Self);
        currentPitch = newPitch;
    }
}
