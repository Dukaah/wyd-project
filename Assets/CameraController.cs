using UnityEngine;
using UnityEngine.InputSystem;

public class CinemachineMMOCamera : MonoBehaviour
{
    [Header("Target (Player)")]
    public Transform target;

    [Header("Zoom")]
    public float zoomSpeed = 5f;
    public float minZoom = 5f;
    public float maxZoom = 20f;

    [Header("Rotação")]
    public float rotationSpeed = 120f;
    public float minPitch = 20f;
    public float maxPitch = 60f;

    private float distance = 10f;
    private float currentYaw = 0f;
    private float currentPitch = 40f;

    void Start()
    {
        if (target != null)
            distance = Vector3.Distance(transform.position, target.position);
    }

    void LateUpdate()
    {
        if (target == null) return;

        // --- ZOOM ---
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll != 0)
        {
            distance = Mathf.Clamp(distance - scroll * zoomSpeed * Time.deltaTime, minZoom, maxZoom);
        }

        // --- ROTAÇÃO ---
        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            currentYaw += delta.x * rotationSpeed * Time.deltaTime;
            currentPitch -= delta.y * rotationSpeed * Time.deltaTime;
            currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);
        }

        // --- Nova posição da CinemachineCamera ---
        Vector3 dir = Quaternion.Euler(currentPitch, currentYaw, 0) * Vector3.back;
        transform.position = target.position + dir * distance;
        transform.LookAt(target.position);
    }
}
