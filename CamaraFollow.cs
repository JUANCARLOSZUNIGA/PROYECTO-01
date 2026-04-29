using UnityEngine;

public class CameraFollowPlatformer : MonoBehaviour
{
    public Transform target;         // El jugador
    public float smoothSpeed = 0.125f;
    public float minX = 0f;          // Límite izquierdo del mapa
    public float maxX = 10000f;        // Límite derecho del mapa

    private float fixedY;
    private float fixedZ;

    void Start()
    {
        fixedY = transform.position.y;
        fixedZ = transform.position.z;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Seguir al jugador solo en X, dentro de los límites
        float targetX = Mathf.Clamp(target.position.x, minX, maxX);
        Vector3 desiredPosition = new Vector3(targetX, fixedY, fixedZ);
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}