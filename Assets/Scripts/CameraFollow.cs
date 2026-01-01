using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Camera Movement")]
    public float moveSpeed = 5f;

    [Header("Background (assign the background SpriteRenderer)")]
    public SpriteRenderer backgroundRenderer;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;

        if (backgroundRenderer == null)
        {
            Debug.LogError("CameraFollow: backgroundRenderer is NOT assigned. Drag your Background SpriteRenderer into it.");
        }
    }

    void Update()
    {
        float input = Input.GetAxis("Horizontal");
        if (Mathf.Abs(input) <= 0.01f) return;

        float newX = transform.position.x + input * moveSpeed * Time.deltaTime;

        if (cam == null || backgroundRenderer == null)
        {
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
            return;
        }

        float halfWidth = cam.orthographicSize * cam.aspect;

        Bounds b = backgroundRenderer.bounds;
        float leftEdge = b.min.x;
        float rightEdge = b.max.x;

        float minX = leftEdge + halfWidth;
        float maxX = rightEdge - halfWidth;

        if (minX > maxX)
        {
            newX = b.center.x;
        }
        else
        {
            newX = Mathf.Clamp(newX, minX, maxX);
        }

        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }
}
