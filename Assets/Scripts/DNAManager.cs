using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class DNASequencerMiniGame : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dnaUIPanel;
    public TextMeshProUGUI targetSequenceText;
    public TextMeshProUGUI playerSequenceText;
    public Slider timerSlider;

    [Header("Game Settings")]
    public string[] bases = { "A", "T", "G", "C" };
    public float maxTime = 10f;

    private string targetSequence;
    private string playerSequence;
    private float timeRemaining;
    private bool isActive;
    private int hazardLevel;

    public int length = 4; // Length of the DNA sequence to match
    

    void Start()
    {
        dnaUIPanel.SetActive(false);
    }

    public void StartDNASequencing(int level)
    {
        hazardLevel = level;
        isActive = true;
        dnaUIPanel.SetActive(true);

        // Generate target sequence based on hazard level
        targetSequence = GenerateSequence(length);
        playerSequence = "";

        targetSequenceText.text = "Target: " + targetSequence;
        playerSequenceText.text = "Input: ";

        // Timer scales with hazard level
        timeRemaining = Mathf.Lerp(maxTime, 4f, (hazardLevel - 1) / 5f);
        timerSlider.maxValue = timeRemaining;
        timerSlider.value = timeRemaining;
    }

    void Update()
    {
        if (!isActive) return;

        // Countdown
        timeRemaining -= Time.deltaTime;
        timerSlider.value = timeRemaining;

        if (timeRemaining <= 0f)
        {
            FailSequencing();
        }
    }

    public void AddBase(string baseLetter)
    {
        if (!isActive) return;

        playerSequence += baseLetter;
        playerSequenceText.text = "Input: " + playerSequence;

        // Check if full sequence is built
        if (playerSequence.Length >= targetSequence.Length)
        {
            if (playerSequence == targetSequence)
                SuccessSequencing();
            else
                FailSequencing();
        }
    }

    void SuccessSequencing()
    {
        Debug.Log("DNA Sequencing Successful!");
        EndSequencing();
        FindObjectOfType<PlayerInteract>().SendMessage("OnSequencingCompleted"); // Notify player script
    }

    void FailSequencing()
    {
        Debug.Log("DNA Sequencing Failed!");
        EndSequencing();
    }

    void EndSequencing()
    {
        isActive = false;
        dnaUIPanel.SetActive(false);
    }

    string GenerateSequence(int length)
    {
        string seq = "";
        for (int i = 0; i < length; i++)
        {
            seq += bases[Random.Range(0, bases.Length)];
        }
        return seq;
    }
    public void PressA() => AddBase("A");
    public void PressT() => AddBase("T");
    public void PressG() => AddBase("G");
    public void PressC() => AddBase("C");
}
