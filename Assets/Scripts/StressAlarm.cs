using UnityEngine;
using TMPro;

public class StressAlarm : MonoBehaviour
{
    public AudioSource alarmSound;         // Looping alarm sound for stress
    public GameObject flashingLight;       // Flashing UI light for stress
    public TextMeshProUGUI warningText;    // Text warning for stress events

    private bool alarmActive = false;

    public void StartAlarm(string message = "STRESS SPIKE! PRESS SPACE!")
    {
        if (alarmActive) return;
        alarmActive = true;

        if (alarmSound != null && !alarmSound.isPlaying)
            alarmSound.Play();

        if (flashingLight != null)
            InvokeRepeating(nameof(FlashLight), 0f, 0.5f);

        if (warningText != null)
        {
            warningText.text = message;
            warningText.gameObject.SetActive(true);
        }

        Debug.Log("Stress alarm started!");
    }

    public void StopAlarm()
    {
        if (!alarmActive) return;
        alarmActive = false;

        if (alarmSound != null)
            alarmSound.Stop();

        if (flashingLight != null)
        {
            CancelInvoke(nameof(FlashLight));
            flashingLight.SetActive(false);
        }

        if (warningText != null)
            warningText.gameObject.SetActive(false);

        Debug.Log("Stress alarm stopped.");
    }

    private void FlashLight()
    {
        if (flashingLight != null)
            flashingLight.SetActive(!flashingLight.activeSelf);
    }
}

