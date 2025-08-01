using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerInteract : MonoBehaviour
{
    public KeyCode interactKey = KeyCode.E;
    private GameObject currentMachine;

    public GameObject interactPrompt; 
    public TextMeshProUGUI tooltip;   
    public ScannerMiniGame scannerMiniGame;
    public DNASequencerMiniGame dNASequencerMiniGame;
    public SedationMinigame SedationMinigame;
    public ExtractorMachine extractionMachine;

    [SerializeField] private VitalMonitor vitalMonitor;
    [SerializeField] private GeneticMutationMachine geneticMutationMachine;

    [Header("Audio")]
    public AudioSource audioSource;             
    public AudioClip gameOverSound;             // 🎵 Game Over SFX
    public AudioClip gameCompleteSound;         // 🎵 Game Completion SFX

    public int hazardLevel = 1;

    private bool hasScanned = false;
    private bool hasSequenced = false;
    private bool ExtractionComplete = false;
    private bool MutationComplete = false;

    public static bool IsTransitioning = false;
    private string lastInteractedMachineName;

    public string GetLastInteractedMachineName() => lastInteractedMachineName;

    void Start()
    {
        interactPrompt.SetActive(false);
        tooltip.text = "";
        PlayerInteract.IsTransitioning = false;
    }

    void Update()
    {
        if (currentMachine != null)
        {
            interactPrompt.SetActive(true);

            if (Input.GetKeyDown(interactKey))
            {
                switch (currentMachine.name)
                {
                    case "Scanner":
                        if (hasScanned) { ShowTooltip("Scan already completed!"); return; }
                        scannerMiniGame?.StartScan(hazardLevel);
                        break;

                    case "DNA Sequencer":
                        if (hasSequenced) { ShowTooltip("DNA sequencing already completed!"); return; }
                        else if (!ExtractionComplete) { ShowTooltip("Extraction not complete!"); return; }
                        dNASequencerMiniGame?.StartDNASequencing(hazardLevel);
                        break;

                    case "Sedation Machine":
                        SedationMinigame?.StartSedation(hazardLevel);
                        break;

                    case "DNA Extractor":
                        if (ExtractionComplete) { ShowTooltip("Extraction already completed!"); return; }
                        extractionMachine?.StartExtraction();
                        break;

                    case "Door":
                        HandleDoorInteraction();
                        break;

                    case "Vital Monitor":
                        vitalMonitor?.OpenVitalMonitor();
                        break;

                    case "Mutation Machine":
                        if (MutationComplete) { ShowTooltip("Mutation already cured!"); return; }
                        geneticMutationMachine?.StartMutationMinigame();
                        break;

                    default:
                        interactPrompt.SetActive(false);
                        break;
                }
            }
        }
        else interactPrompt.SetActive(false);

        lastInteractedMachineName = currentMachine != null ? currentMachine.name : null;
    }

    private void HandleDoorInteraction()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        bool baseTasksComplete = hasScanned && hasSequenced && ExtractionComplete;
        bool canAdvance = baseTasksComplete && (!currentSceneName.Contains("Day 3") || MutationComplete);

        if (canAdvance)
        {
            IsTransitioning = true;
            PlayGameCompleteSound(); // Play Win Sound
            LoadNextSceneWithMessage();
        }
        else
        {
            ShowTooltip(!baseTasksComplete ? "You must complete all tasks first!" : "You must cure the mutation to advance!");
        }
    }

    public void OnGameOver()
    {
        // Call this method when triggering game over elsewhere
        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound);

        ShowTooltip("Game Over!");
        Debug.Log("Game Over triggered.");
    }

    private void PlayGameCompleteSound()
    {
        if (audioSource != null && gameCompleteSound != null)
            audioSource.PlayOneShot(gameCompleteSound);
    }

    private void LoadNextSceneWithMessage()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            ShowTooltip("No more scenes. The game has ended!");
            PlayGameCompleteSound(); // ✅ Play sound on true completion
            Debug.Log("No more scenes. Game Ended.");
            return;
        }

        string nextSceneName = System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(nextSceneIndex));
        string displayMessage = nextSceneName.Contains("Day") ? nextSceneName : "The End";

        FadeController fadeController = FindObjectOfType<FadeController>();
        if (fadeController != null)
            fadeController.FadeToScene(nextSceneName, displayMessage);
        else
            SceneManager.LoadScene(nextSceneName);
    }

    // Task completion callbacks
    public void OnScanCompleted() { hasScanned = true; ShowTooltip("Scan completed successfully!"); }
    public void OnSequencingCompleted() { hasSequenced = true; ShowTooltip("DNA sequencing complete!"); }
    public void OnExtractionCompleted() { ExtractionComplete = true; ShowTooltip("Extraction complete!"); }
    public void OnMutationCompleted() { MutationComplete = true; ShowTooltip("Mutation cured!"); }

    private void ShowTooltip(string message) => tooltip.text = message;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Machine")) currentMachine = collision.gameObject;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Machine") && collision.gameObject == currentMachine)
        {
            currentMachine = null;
            tooltip.text = "";
        }
    }
}
