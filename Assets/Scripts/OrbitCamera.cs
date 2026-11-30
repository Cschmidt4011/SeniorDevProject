using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Keeps the camera orbiting the board plane. Hold right mouse to rotate, scroll to zoom.
/// Distance and tilt are clamped, so the camera can never drift away from the plane or go under it.
/// Left click is untouched, since GridController uses it for selection.
/// </summary>
public class OrbitCamera : MonoBehaviour
{
    [Tooltip("The plane in the scene to look at. The camera orbits the center of this renderer.")]
    [SerializeField] private Renderer targetPlane;

    [Header("Distance from plane center")]
    [SerializeField, Min(0.1f)] private float minDistance = 6f;
    [SerializeField, Min(0.1f)] private float maxDistance = 18f;
    [Tooltip("How far one scroll notch moves the camera.")]
    [SerializeField] private float zoomStep = 1f;

    [Header("Tilt (0 = level with plane, 90 = straight down)")]
    [SerializeField, Range(1f, 89f)] private float minPitch = 15f;
    [SerializeField, Range(1f, 89f)] private float maxPitch = 85f;

    [Header("Rotation")]
    [Tooltip("Degrees rotated per pixel of mouse movement.")]
    [SerializeField] private float rotateSpeed = 0.2f;

    private float yaw;
    private float pitch;
    private float distance;

    void Start()
    {
        if (targetPlane == null)
        {
            Debug.LogError("OrbitCamera: assign the Target Plane in the Inspector.", this);
            enabled = false;
            return;
        }

        // Start from wherever the camera was placed in the scene.
        Vector3 toPlane = targetPlane.bounds.center - transform.position;
        distance = toPlane.magnitude;
        yaw = Mathf.Atan2(toPlane.x, toPlane.z) * Mathf.Rad2Deg;
        pitch = Mathf.Atan2(-toPlane.y, new Vector2(toPlane.x, toPlane.z).magnitude) * Mathf.Rad2Deg;
        ApplyOrbit();
    }

    // LateUpdate so the camera moves after the game logic for the frame is done.
    void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            if (mouse.rightButton.isPressed)
            {
                // Mouse delta is already per-frame, so it is not multiplied by deltaTime.
                Vector2 delta = mouse.delta.ReadValue();
                yaw += delta.x * rotateSpeed;
                pitch -= delta.y * rotateSpeed;
            }

            // Clamped because some platforms/settings report 120 per notch instead of 1.
            float scroll = Mathf.Clamp(mouse.scroll.ReadValue().y, -1f, 1f);
            distance -= scroll * zoomStep;
        }

        ApplyOrbit();
    }

    void ApplyOrbit()
    {
        yaw = Mathf.Repeat(yaw, 360f);
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 position = targetPlane.bounds.center - rotation * Vector3.forward * distance;
        transform.SetPositionAndRotation(position, rotation);
    }

    void OnValidate()
    {
        maxDistance = Mathf.Max(minDistance, maxDistance);
        maxPitch = Mathf.Max(minPitch, maxPitch);
    }
}
