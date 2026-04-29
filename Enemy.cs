using UnityEngine;

public class PlantEnemy : MonoBehaviour
{
    public Animator animator;
    public float detectionRadius = 2f;
    public LayerMask playerLayer;
    public int health = 1;

    private bool isDead = false;
    private bool hasAttacked = false;

    void Update()
    {
        if (isDead) return;

        // Detectar si el jugador está cerca
        Collider2D playerNearby = Physics2D.OverlapCircle(transform.position, detectionRadius, playerLayer);
        if (playerNearby != null && !hasAttacked)
        {
            // Activar animación de ataque
            animator.Play("Plantattack");

            // Respawn y quitar vida al player
            PlayerRespawn respawn = playerNearby.GetComponent<PlayerRespawn>();
            if (respawn != null)
            {
                respawn.Respawn();

                GameManager gm = FindObjectOfType<GameManager>();
                if (gm != null)
                {
                    gm.LoseLife();
                }
            }

            hasAttacked = true;
            Invoke(nameof(ResetAttack), 1f); // cooldown
        }
    }

    void ResetAttack()
    {
        hasAttacked = false;
    }

    // 🔴 El enemigo recibe daño del Player
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;
        if (health <= 0)
        {
            isDead = true;

            // Activar trigger EnemyDead
            animator.SetTrigger("EnemyDead");
        }
    }

    // 🔴 Cuando el Player entra en el collider AttackEnemy
    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        if (other.CompareTag("Player") && other.gameObject.name == "AttackEnemy")
        {
            PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
            if (respawn != null)
            {
                respawn.Respawn();
            }

            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.LoseLife();
            }

            animator.Play("Plantattack");
        }
    }

    // 🔴 Método llamado al final de la animación EnemyDead (Animation Event)
    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}