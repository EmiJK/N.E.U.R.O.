using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // zaidejas
    public float smoothSpeed = 0.15f;

    [Header("Horizontal Limits")]
    public float minX;   // minimalus X
    public float maxX;   // maksimalus X

    private float startY; // originalus kameros Y

    private void Start()
    {
        // issaugome dabar esanti kameros Y
        startY = transform.position.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Kamera seka tik X
        float desiredX = target.position.x;

        // Apribojame X
        float clampedX = Mathf.Clamp(desiredX, minX, maxX);

        Vector3 targetPos = new Vector3(clampedX, startY, transform.position.z);

        // Smooth
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed);
    }
}
