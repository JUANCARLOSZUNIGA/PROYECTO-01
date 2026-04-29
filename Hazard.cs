using UnityEngine;

public class Hazard : MonoBehaviour
{
    private Vector3 playerStartPosition;

    void Start()
    {
        // Buscar al jugador por etiqueta y guardar su posición inicial
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerStartPosition = player.transform.position;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Reposicionar al jugador en su punto de inicio
            other.transform.position = playerStartPosition;
        }
    }
}