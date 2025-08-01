using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GeneticMutationMachine : MonoBehaviour
{
    [Header("UI References")]
    public GameObject mutationUIPanel;
    public TextMeshProUGUI referenceSequenceText;
    public TextMeshProUGUI mutatedSequenceText;
    public Slider timerSlider;

    [Header("Buttons for fixing bases")]
    public Button[] baseButtons;  // Assign buttons for each base in inspector

    [Header("Settings")]
    public string[] bases = { "A", "T", "G", "C" };
    public int sequenceLength = 6;
    public float maxTime = 12f;

    private string referenceSequence;
    private string mutatedSequence;
    private float timeRemaining;
    private bool isActive;

    public Sedation sedationSystem;

    void Start()
    {
        mutationUIPanel.SetActive(false);
    }

    public void StartMutationMinigame()
    {
        isActive = true;
        mutationUIPanel.SetActive(true);

        referenceSequence = GenerateSequence(sequenceLength);
        mutatedSequence = MutateSequence(referenceSequence);

        referenceSequenceText.text = "Healthy: " + referenceSequence;
        mutatedSequenceText.text = "Mutated: " + mutatedSequence;

        UpdateButtonLabels();

        timeRemaining = maxTime;
        timerSlider.maxValue = maxTime;
        timerSlider.value = maxTime;

        // Setup button callbacks
        for (int i = 0; i < baseButtons.Length; i++)
        {
            int index = i; // capture variable for lambda
            baseButtons[i].onClick.RemoveAllListeners();
            baseButtons[i].onClick.AddListener(() => CorrectBase(index));
        }
    }

    void Update()
    {
        if (!isActive) return;

        // Timer countdown
        timeRemaining -= Time.deltaTime;
        timerSlider.value = timeRemaining;

        if (timeRemaining <= 0f)
            FailMutation();
    }

    public void CorrectBase(int index)
    {
        if (!isActive) return;

        char[] chars = mutatedSequence.ToCharArray();
        chars[index] = referenceSequence[index]; 
        mutatedSequence = new string(chars);
        mutatedSequenceText.text = "Mutated: " + mutatedSequence;

        UpdateButtonLabels();

        // Check if mutation is fixed
        if (mutatedSequence == referenceSequence)
            SuccessMutation();
    }

    void UpdateButtonLabels()
    {
        for (int i = 0; i < baseButtons.Length; i++)
        {
            if (i < mutatedSequence.Length)
            {
                TextMeshProUGUI buttonText = baseButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                    buttonText.text = mutatedSequence[i].ToString();

                baseButtons[i].interactable = mutatedSequence[i] != referenceSequence[i];
            }
            else
            {
                baseButtons[i].gameObject.SetActive(false);
            }
        }
    }

    void SuccessMutation()
    {
        Debug.Log("Mutation corrected successfully!");
        EndMinigame();
        FindObjectOfType<PlayerInteract>().SendMessage("OnMutationCompleted");
    }

    void FailMutation()
    {
        Debug.LogWarning("Mutation failed! Sedation dropped.");
        sedationSystem.sedationLevel = Mathf.Clamp01(sedationSystem.sedationLevel - 0.2f);
        EndMinigame();
    }

    void EndMinigame()
    {
        isActive = false;
        mutationUIPanel.SetActive(false);
    }

    string GenerateSequence(int length)
    {
        string seq = "";
        for (int i = 0; i < length; i++)
            seq += bases[Random.Range(0, bases.Length)];
        return seq;
    }

    string MutateSequence(string seq)
{
    char[] chars = seq.ToCharArray();
    int mutationCount = Random.Range(1, 3); // 1-2 random mutations

    for (int i = 0; i < mutationCount; i++)
    {
        int idx = Random.Range(0, chars.Length);

        // Force a change by picking a different base
        char originalBase = chars[idx];
        char newBase;
        do
        {
            newBase = bases[Random.Range(0, bases.Length)][0];
        }
        while (newBase == originalBase); // Ensure it's different

        chars[idx] = newBase;
    }

    return new string(chars);
}
}
