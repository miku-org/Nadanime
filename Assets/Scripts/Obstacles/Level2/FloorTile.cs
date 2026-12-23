using UnityEngine;

public class FloorTile : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private bool isPermanent = false;

    public bool IsPermanent
    {
        get { return isPermanent; }
    }

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isPermanent = GameManager.instance
            .IsFloorPermanent(gameObject.name);

        // Semua tile terlihat pada awal scene.
        meshRenderer.enabled = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPermanent = true;
            meshRenderer.enabled = true;

            GameManager.instance.SavePermanentFloor(gameObject.name);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
