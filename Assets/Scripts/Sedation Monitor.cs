using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SedationAlarm : MonoBehaviour
{
    [Header("References")]
    public Sedation sedation;          // Reference to Sedation script
    public AudioSource alarmSound;     // Looping alarm sound
    public float lowSedationThreshold = 0.25f; // Trigger alarm at 25% sedation

    [Header("UI Elements")]
    public GameObject flashingLight;          // flashing UI light
    public TextMeshProUGUI warningText;       // Low sedation warning text

    private bool alarmActive = false;
    private bool deathTriggered = false;

    void Update()
    {
        if (PlayerInteract.IsTransitioning) return;
        if (sedation == null) return;

        float currentSedation = sedation.sedationLevel;

        // Trigger alarm at low sedation
        if (currentSedation <= lowSedationThreshold && !alarmActive && !deathTriggered)
        {
            StartAlarm();
        }
        else if (currentSedation > lowSedationThreshold && alarmActive && !deathTriggered)
        {
            StopAlarm();
        }

        // Trigger death scene when sedation hits 0
        if (currentSedation <= 0f && !deathTriggered)
        {
            TriggerDeathScene();
        }
    }

    void StartAlarm()
    {
        alarmActive = true;

        if (alarmSound != null && !alarmSound.isPlaying) alarmSound.Play();
        if (flashingLight != null) InvokeRepeating(nameof(FlashLight), 0f, 0.5f);

        if (warningText != null)
        {
            warningText.text = "Sedation Critically Low!";
            warningText.gameObject.SetActive(true);
        }

        Debug.Log("Sedation dangerously low!");
    }

    void StopAlarm()
    {
        alarmActive = false;

        if (alarmSound != null) alarmSound.Stop();
        if (flashingLight != null)
        {
            CancelInvoke(nameof(FlashLight));
            flashingLight.SetActive(false);
        }

        if (warningText != null) warningText.gameObject.SetActive(false);

        Debug.Log("Alarm Stopped: Sedation stabilized.");
    }

    void FlashLight()
    {
        flashingLight.SetActive(!flashingLight.activeSelf); // Toggle light visibility
    }

    // 💀 Death Scene Loader
    void TriggerDeathScene()
    {
        deathTriggered = true;
        StopAlarm(); // Stop low sedation alarm
        Debug.Log("Player has died! Sedation reached 0.");

        // Store previous scene index so we can retry it later
        PlayerPrefs.SetInt("PreviousScene", SceneManager.GetActiveScene().buildIndex);

        // Load Death Screen Scene
        SceneManager.LoadScene("DeathScreen"); // Make sure to add this scene to Build Settings!
    }
}
