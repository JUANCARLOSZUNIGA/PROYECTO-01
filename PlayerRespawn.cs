using UnityEngine;
using System.Collections;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 currentRespawnPoint;
    public Transform groundCheck;
    public LayerMask groundLayer;

    public Animator animator;
    public GameObject gameOverCanvas; // mensaje GameOver

    // 🔊 Sonido de muerte
    public AudioSource audioSource;
    public AudioClip deadPlayerSound;

    private bool isGameOver = false;

    void Start()
    {
        currentRespawnPoint = transform.position;

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);
    }

    public void SetRespawnPoint(Vector3 newPoint)
    {
        currentRespawnPoint = newPoint;
    }

    public void Respawn()
    {
        if (isGameOver) return; // si ya está en GameOver, no respawnea

        // Activar animación de muerte
        if (animator != null)
            animator.SetTrigger("PlayerDead");

        // 🔊 Reproducir sonido de muerte
        if (audioSource != null && deadPlayerSound != null)
            audioSource.PlayOneShot(deadPlayerSound);

        // Esperar y reposicionar
        StartCoroutine(RespawnAfterDelay());
    }

    private IEnumerator RespawnAfterDelay()
    {
        // Espera a que termine la animación de PlayerDead
        yield return new WaitForSeconds(1f); // ajusta según duración de la animación

        // Reposicionar al punto de respawn
        transform.position = currentRespawnPoint;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        StartCoroutine(ResetAnimatorNextFrame());
    }

    private IEnumerator ResetAnimatorNextFrame()
    {
        yield return new WaitForFixedUpdate();

        if (animator != null)
        {
            bool grounded = Physics2D.OverlapCircle(groundCheck.position, 0.3f, groundLayer);
            animator.SetBool("isJump", false);
            animator.SetBool("isGrounded", grounded);
            animator.SetBool("isWalk", false);
        }
    }

    // Método para activar GameOver desde GameManager
    public void TriggerGameOver()
    {
        isGameOver = true;

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(true);

        // Detener el juego
        Time.timeScale = 0f;
    }
}