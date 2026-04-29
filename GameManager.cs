using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int maxLives = 3;          // Número máximo de vidas
    private int currentLives;         // Vidas actuales

    public Image[] hearts;            // Array de imágenes de corazones
    public Canvas gameOverCanvas;     // Canvas que contiene el texto "GAME OVER"
    public Animator playerAnimator;   // Referencia al Animator del Player

    // 🔊 Sonidos
    public AudioSource audioSource;
    public AudioClip deadPlayerSound;
    public AudioClip gameOverSound;

    void Start()
    {
        currentLives = maxLives;
        UpdateHeartsUI();

        if (gameOverCanvas != null)
            gameOverCanvas.gameObject.SetActive(false);
    }

    // Método para restar una vida
    public void LoseLife()
    {
        currentLives--;
        UpdateHeartsUI();

        // Animación de muerte
        if (playerAnimator != null)
            playerAnimator.Play("PlayerDead");

        // Sonido de muerte
        if (audioSource != null && deadPlayerSound != null)
            audioSource.PlayOneShot(deadPlayerSound);

        if (currentLives <= 0)
        {
            GameOver();
        }
    }

    // Actualiza los corazones en pantalla
    private void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].gameObject.SetActive(i < currentLives);
        }
    }

    // Termina el juego
    private void GameOver()
    {
        if (gameOverCanvas != null)
            gameOverCanvas.gameObject.SetActive(true);

        // 🔇 Detener todos los sonidos
        AudioListener.pause = true;

        // 🔊 Reproducir sonido de GameOver (ignora el pause)
        if (audioSource != null && gameOverSound != null)
        {
            audioSource.ignoreListenerPause = true;
            audioSource.PlayOneShot(gameOverSound);
        }

        Time.timeScale = 0f; // Detener el juego
    }
}