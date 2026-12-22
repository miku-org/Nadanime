using UnityEngine;
using UnityEngine.InputSystem;

public class CameraDirection : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionAsset inputAction;
    private string actionMapName = "Camera";
    private string lookActionName = "Look";
    private string orbitActionName = "Orbit";
    private string zoomActionName = "Zoom";

    [Header("Orbit Center")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1f, 0f);
    [SerializeField] private bool useInitialCameraPosition = true;

    [Header("Orbit")]
    private float mouseSensitivity = 0.4f;
    private float minPitch = -15f;
    private float maxPitch = 70f;

    [Header("Zoom")]
    private float distance = 6f;
    private float minDistance = 2f;
    private float maxDistance = 12f;
    private float zoomSpeed = 0.5f;

    private InputAction lookAction;
    private InputAction orbitAction;
    private InputAction zoomAction;

    private float yaw;
    private float pitch = 20f;

    private void Awake()
    {
        if (inputAction == null)
        {
            enabled = false;
            return;
        }

        InputActionMap map = inputAction.FindActionMap(actionMapName);

        if (map == null)
        {
            enabled = false;
            return;
        }

        lookAction = map.FindAction(lookActionName);
        orbitAction = map.FindAction(orbitActionName);
        zoomAction = map.FindAction(zoomActionName);

        if (lookAction == null || orbitAction == null || zoomAction == null)
        {
            enabled = false;
        }
    }

    private void OnEnable()
    {
        lookAction?.Enable();
        orbitAction?.Enable();
        zoomAction?.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        lookAction?.Disable();
        orbitAction?.Disable();
        zoomAction?.Disable();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Start()
    {
        if (target == null)
        {
            enabled = false;
            return;
        }

        Vector3 focusPosition = target.position + targetOffset;
        Vector3 offset = transform.position - focusPosition;

        if (useInitialCameraPosition && offset.sqrMagnitude > 0.001f)
        {
            distance = Mathf.Clamp(offset.magnitude, minDistance, maxDistance);
            Vector3 directionToCamera = offset.normalized;
            yaw = Mathf.Atan2(directionToCamera.x, directionToCamera.z) * Mathf.Rad2Deg;
            pitch = Mathf.Asin(directionToCamera.y) * Mathf.Rad2Deg;
        }
        else
        {
            yaw = transform.eulerAngles.y;
            pitch = 20f;
        }

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private void LateUpdate()
    {
        if (target == null || lookAction == null || orbitAction == null || zoomAction == null)
            return;

        HandleCursor();
        HandleOrbit();
        HandleZoom();
        UpdateOrbitPosition();
    }

    private void HandleCursor()
    {
        bool showCursor = orbitAction != null && orbitAction.IsPressed();
        Cursor.visible = showCursor;
        Cursor.lockState = showCursor ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void HandleOrbit()
    {
        if (orbitAction != null && orbitAction.IsPressed())
            return;

        Vector2 delta = lookAction.ReadValue<Vector2>();

        yaw += delta.x * mouseSensitivity;
        pitch -= delta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private void HandleZoom()
    {
        Vector2 scroll = zoomAction.ReadValue<Vector2>();

        if (Mathf.Abs(scroll.y) > 0.01f)
        {
            distance -= Mathf.Sign(scroll.y) * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }
    }

    private void UpdateOrbitPosition()
    {
        Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 offset = orbitRotation * (Vector3.back * distance);

        Vector3 focusPosition = target.position + targetOffset;
        transform.position = focusPosition + offset;
        transform.LookAt(focusPosition, Vector3.up);
    }
}
