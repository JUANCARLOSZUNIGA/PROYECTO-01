using UnityEngine;

public class ParallaxController : MonoBehaviour
{
    [System.Serializable]
    public class ParallaxLayer
    {
        public Transform layerTransform;
        public float parallaxFactor; // Cuanto más bajo, más lejos parece
    }

    public ParallaxLayer[] layers;
    private Vector3 previousCameraPosition;

    void Start()
    {
        previousCameraPosition = Camera.main.transform.position;
    }

    void LateUpdate()
    {
        Vector3 cameraDelta = Camera.main.transform.position - previousCameraPosition;

        foreach (ParallaxLayer layer in layers)
        {
            Vector3 newPos = layer.layerTransform.position;
            newPos.x += cameraDelta.x * layer.parallaxFactor;
            layer.layerTransform.position = newPos;
        }

        previousCameraPosition = Camera.main.transform.position;
    }
}