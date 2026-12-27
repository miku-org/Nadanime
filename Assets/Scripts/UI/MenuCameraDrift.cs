using UnityEngine;

// Menggerakkan kamera menu pelan-pelan di sekitar posisi awalnya.
public class MenuCameraDrift : MonoBehaviour
{
    [SerializeField] private Vector3 range = new Vector3(1.6f, 0.6f, 0f);
    [SerializeField] private float yawRange = 1.2f;
    [SerializeField] private float period = 18f;

    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void Update()
    {
        float phase = Time.timeSinceLevelLoad / period * Mathf.PI * 2f;
        Vector3 offset = new Vector3(Mathf.Sin(phase) * range.x, Mathf.Sin(phase * 0.7f) * range.y, 0f);

        transform.position = startPosition + startRotation * offset;
        transform.rotation = Quaternion.Euler(0f, -Mathf.Sin(phase) * yawRange, 0f) * startRotation;
    }
}
