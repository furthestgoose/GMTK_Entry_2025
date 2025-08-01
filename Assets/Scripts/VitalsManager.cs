using UnityEngine;
using TMPro;

public class VitalMonitor : MonoBehaviour
{
    [Header("References")]
    public Sedation sedationSystem;
    public TextMeshProUGUI vitalWarningText;
    public AudioSource alarmSound;      
    public GameObject flashingLight;   
    public GameObject vitalUIPanel;    

    [Header("Settings")]
    public float stressInterval = 8f;       // Time between stress events
    public float reactionTime = 3f;         // Time to react to stress
    public float sedationPenalty = 0.25f;   // Penalty for failing stress event

    private float stressTimer;
    private bool stressActive = false;
    private float reactionTimer;
    private bool monitorOpen = false;

    void Start()
    {
        HideWarning();
        if (vitalUIPanel != null) vitalUIPanel.SetActive(false); // Start closed
        stressTimer = stressInterval;
    }

    void Update()
    {
        HandleBackgroundStressTimer();

        if (Input.GetKeyDown(KeyCode.Escape)){
            CloseVitalMonitor();
        }

        // Handle stress input if active
        if (stressActive)
        {
            HandleStressReaction();
        }else if (monitorOpen)
        {
            ShowWarning("All Vitals Normal");
        }
    }

    // Background countdown for stress events
    private void HandleBackgroundStressTimer()
    {
        if (!stressActive)
        {
            stressTimer -= Time.deltaTime;
            if (stressTimer <= 0f)
                TriggerStressEvent();
        }
    }

    // Trigger stress regardless of monitor state
    private void TriggerStressEvent()
    {
        stressActive = true;
        reactionTimer = reactionTime;
        stressTimer = 0f; // Reset so it doesn't retrigger immediately

        Debug.Log("Stress spike triggered!");

        // Show UI warning only if monitor is already open
        if (monitorOpen)
            ShowWarning("STRESS SPIKE! PRESS SPACE!");

        StartAlarm();
    }

    // Player must react within the timer
    private void HandleStressReaction()
    {
        reactionTimer -= Time.deltaTime;

        if (monitorOpen && Input.GetKeyDown(KeyCode.Space))
        {
            ResolveStressEvent();
        }
        else if (reactionTimer <= 0f)
        {
            FailStressEvent();
        }
    }

    private void ResolveStressEvent()
    {
        stressActive = false;
        stressTimer = stressInterval;
        HideWarning();
        StopAlarm();
        Debug.Log("Stress resolved successfully.");
    }

    private void FailStressEvent()
    {
        stressActive = false;
        stressTimer = stressInterval;
        sedationSystem.sedationLevel = Mathf.Clamp01(sedationSystem.sedationLevel - sedationPenalty);

        HideWarning();
        StopAlarm();

        Debug.LogWarning("Stress event failed: Sedation dropped!");
    }

    // Vital Monitor UI Controls (like DNASequencer)
    public void OpenVitalMonitor()
    {
        monitorOpen = true;
        vitalUIPanel.SetActive(true);
        HideWarning();

        // If stress is currently active, show warning immediately
        if (stressActive)
            ShowWarning("STRESS SPIKE! PRESS SPACE!");
    }

    public void CloseVitalMonitor()
    {
        monitorOpen = false;
        vitalUIPanel.SetActive(false);
        HideWarning();
    }

    // Warning UI
    private void ShowWarning(string message)
    {
        if (vitalWarningText != null)
        {
            vitalWarningText.text = message;
            vitalWarningText.gameObject.SetActive(true);
        }
    }

    private void HideWarning()
    {
        if (vitalWarningText != null)
            vitalWarningText.gameObject.SetActive(false);
    }

    // Alarm Control
    private void StartAlarm()
    {
        if (alarmSound != null && !alarmSound.isPlaying) alarmSound.Play();
        if (flashingLight != null) InvokeRepeating(nameof(FlashLight), 0f, 0.5f);
    }

    private void StopAlarm()
    {
        if (alarmSound != null) alarmSound.Stop();
        if (flashingLight != null)
        {
            CancelInvoke(nameof(FlashLight));
            flashingLight.SetActive(false);
        }
    }

    private void FlashLight()
    {
        if (flashingLight != null)
            flashingLight.SetActive(!flashingLight.activeSelf);
    }
}
