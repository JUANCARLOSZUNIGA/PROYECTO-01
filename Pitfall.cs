using UnityEngine;
using System.Collections; // Necesario para IEnumerator y corrutinas

public class Pitfall : MonoBehaviour
{
    public Transform respawnPoint;   // Punto al que se teletransportará el jugador
    public LayerMask groundLayer;    // Capa de suelo para detección

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Teletransportar al jugador al punto de respawn
            other.transform.position = respawnPoint.position;

            // Reiniciar velocidad si usa Rigidbody2D
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero; // ← corregido
            }

            // Resetear Animator en el siguiente FixedUpdate
            StartCoroutine(ResetAnimatorNextFrame(other));

            // 🔴 Restar una vida al jugador
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.LoseLife();
            }
        }
    }

    private IEnumerator ResetAnimatorNextFrame(Collider2D other)
    {
        // Esperar a que la física se procese
        yield return new WaitForFixedUpdate();

        Animator anim = other.GetComponent<Animator>();
        if (anim != null)
        {
            // Chequear si está sobre el suelo
            bool grounded = Physics2D.OverlapCircle(other.transform.position, 0.3f, groundLayer);

            // Forzar parámetros del Animator
            anim.SetBool("isJump", false);
            anim.SetBool("isGrounded", grounded);
            anim.SetBool("isWalk", false); // opcional: reaparece quieto
        }
    }
}