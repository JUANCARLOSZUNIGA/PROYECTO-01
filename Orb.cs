using UnityEngine;

public class Orb : MonoBehaviour
{
    public string orbTakeAnimation = "OrbTake";
    public float destroyDelay = 0.5f; // Tiempo para dejar que la animación se reproduzca

    private bool collected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            // Activar animación OrbTake en el jugador
            Animator playerAnimator = other.GetComponent<Animator>();
            if (playerAnimator != null)
            {
                playerAnimator.Play(orbTakeAnimation);
            }

            // 🔋 Aumentar energía del jugador en 100 puntos
            PlayerEnergy playerEnergy = other.GetComponent<PlayerEnergy>();
            if (playerEnergy != null)
            {
                playerEnergy.AddEnergy(100);
            }

            // Desactivar visual y colisión del orb
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            // Destruir después del retraso
            Destroy(gameObject, destroyDelay);
        }
    }
}