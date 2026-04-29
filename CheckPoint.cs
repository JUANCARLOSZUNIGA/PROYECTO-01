using UnityEngine;
using TMPro;

public class CheckPoint : MonoBehaviour
{
    public TextMeshProUGUI winLevelText; // ← TMP

    // 🔊 Sonido de victoria
    public AudioSource audioSource;
    public AudioClip winLevelSound;

    void Start()
    {
        winLevelText.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            winLevelText.gameObject.SetActive(true);
            winLevelText.text = "GANASTE EL NIVEL";

            // 🔇 Detener todos los sonidos actuales
            AudioListener.pause = true;

            // 🔊 Reproducir sonido de victoria (desde un AudioSource que no esté pausado)
            if (audioSource != null && winLevelSound != null)
            {
                // aseguramos que este AudioSource no esté afectado por el pause
                audioSource.ignoreListenerPause = true;
                audioSource.PlayOneShot(winLevelSound);
            }

            Time.timeScale = 0f;
        }
    }
}