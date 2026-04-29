using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerEnergy : MonoBehaviour
{
    public int energyPoints = 0;
    public TextMeshProUGUI energyText;   // Texto TMP dentro del Canvas HUD
    public Image energyIcon;             // Ícono de energía

    // 🔊 Sonido de orb
    public AudioSource audioSource;
    public AudioClip orbSound;

    void Start()
    {
        UpdateEnergyUI();
    }

    public void AddEnergy(int amount)
    {
        energyPoints += amount;
        UpdateEnergyUI();

        // 🔊 Reproducir sonido de orb
        if (audioSource != null && orbSound != null)
            audioSource.PlayOneShot(orbSound);
    }

    private void UpdateEnergyUI()
    {
        if (energyText != null)
            energyText.text = energyPoints.ToString();
    }
}