using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class ExtractorMachine : MonoBehaviour
{
    [Header("UI Elements")]
    public Slider extractionProgressSlider;
    public TextMeshProUGUI extractionStatusText; 

    [Header("Extraction Settings")]
    public float extractionDuration = 10f;  // Total time for extraction
    public float sedationLossMultiplier = 2f; // How much faster sedation drops while extracting

    [Header("Audio")]
    public AudioSource audioSource;         // Assign in Inspector
    public AudioClip extractionStartSound;  // Sound effect played when extraction starts
    public AudioClip extractionCompleteSound; 

    private Sedation sedationSystem;
    private bool isExtracting = false;

    void Start()
    {
        // Find Sedation system in scene (or assign it manually)
        sedationSystem = FindObjectOfType<Sedation>();

        if (extractionProgressSlider != null)
            extractionProgressSlider.gameObject.SetActive(false);
    }

    public void StartExtraction()
    {
        if (!isExtracting)
        {
            Debug.Log("Starting extraction process...");
            isExtracting = true;

            // 🎵 Play extraction start sound
            if (audioSource != null && extractionStartSound != null)
                audioSource.PlayOneShot(extractionStartSound);

            if (extractionStatusText != null)
            {
                extractionStatusText.text = "Extracting";
                extractionStatusText.gameObject.SetActive(true);
            }
            if (extractionProgressSlider != null)
            {
                extractionProgressSlider.value = 0f;
                extractionProgressSlider.gameObject.SetActive(true);
            }
            StartCoroutine(ExtractRoutine());
        }
    }

    private IEnumerator ExtractRoutine()
    {
        float elapsed = 0f;

        while (elapsed < extractionDuration)
        {
            elapsed += Time.deltaTime;

            // Update extraction progress UI
            if (extractionProgressSlider != null)
                extractionProgressSlider.value = Mathf.Clamp01(elapsed / extractionDuration);

            // Speed up sedation loss during extraction
            if (sedationSystem != null)
            {
                sedationSystem.sedationLevel -= sedationSystem.sedationDecayRate * sedationLossMultiplier * Time.deltaTime;
                sedationSystem.sedationLevel = Mathf.Clamp01(sedationSystem.sedationLevel);
            }

            yield return null;
        }

        // Extraction finished
        if (extractionProgressSlider != null)
            extractionProgressSlider.gameObject.SetActive(false);
        if (extractionStatusText != null)
            extractionStatusText.gameObject.SetActive(false);

        // 🎵 Play completion sound
        if (audioSource != null && extractionCompleteSound != null)
            audioSource.PlayOneShot(extractionCompleteSound);

        isExtracting = false;
        Debug.Log("Extraction complete!");
        FindObjectOfType<PlayerInteract>().SendMessage("OnExtractionCompleted");
    }
}
