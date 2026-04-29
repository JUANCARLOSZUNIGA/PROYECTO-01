using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public float attackRadius = 1.5f;
    public LayerMask enemyLayer;
    public Transform attackPoint;
    public int damage = 1;
    public Animator animator;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            animator.SetTrigger("isAttack"); // Activa la animación de ataque
            PerformAttack();
        }
    }

    void PerformAttack()
    {
        // Detectar enemigos en el radio
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            if (enemy.CompareTag("Enemy")) // 🔴 Verifica el tag Enemy
            {
                PlantEnemy plantEnemy = enemy.GetComponent<PlantEnemy>();
                if (plantEnemy != null)
                {
                    plantEnemy.TakeDamage(damage); // Aplica daño al enemigo
                }
            }
        }
    }

    // Visualización en el editor
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}