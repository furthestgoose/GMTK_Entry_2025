using UnityEngine;
using UnityEngine.UI;
using TMPro;          // Remove if you use UnityEngine.UI.Text instead
using System.Collections;

public class ScannerMiniGame : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject scannerUIPanel;
    public TextMeshProUGUI timerText;   // Change to 'Text' if using old UI Text
    public Button[] sequenceButtons;

    public TextMeshProUGUI sequenceText;

    [Header("Settings")]
    public float maxTime = 10f;

    private int[] currentSequence;
    private int currentStep;
    private float timeRemaining;
    private bool isScanning;

    public int seqLength = 3;

    void Start()
    {
        scannerUIPanel.SetActive(false);
    }

    // Call this to start the scan, pass hazard level 1..N
    public void StartScan(int hazardLevel)
    {
        if (isScanning) return;

        scannerUIPanel.SetActive(true);
        isScanning = true;
        currentStep = 0;
        timeRemaining = Mathf.Lerp(maxTime, 5f, (hazardLevel - 1) / 4f);

        GenerateSequence(seqLength);
        UpdateTimerText();
        HighlightCurrentButton();

        UpdateSequenceText();
    }

    void UpdateSequenceText()
    {
        // Display the whole sequence as button indices or names
        // Example: "Buttons: 0 2 1 3"
        string display = "Sequence: ";
        for (int i = currentStep; i < currentSequence.Length; i++)
        {
            display += currentSequence[i] + " ";
        }
        sequenceText.text = display.Trim();
    }

    void GenerateSequence(int length)
    {
        currentSequence = new int[length];
        for (int i = 0; i < length; i++)
        {
            currentSequence[i] = Random.Range(0, sequenceButtons.Length);
        }
    }

    void Update()
    {
        if (!isScanning) return;

        timeRemaining -= Time.deltaTime;
        UpdateTimerText();

        if (timeRemaining <= 0f)
        {
            ScanFail();
        }
    }

    void UpdateTimerText()
    {
        timerText.text = $"Time: {Mathf.CeilToInt(timeRemaining)} secs";
    }

    // Call this from your button wrappers
    public void OnButtonPressed(int buttonIndex)
    {
        if (!isScanning) return;

        if (currentSequence[currentStep] == buttonIndex)
        {
            currentStep++;
            UpdateSequenceText();

            if (currentStep >= currentSequence.Length)
            {
                ScanSuccess();
            }
            else
            {
                HighlightCurrentButton();
            }
        }
        else
        {
            ScanFail();
        }
    }


    void HighlightCurrentButton()
    {
        // Optional: Visual feedback on current button to press
        for (int i = 0; i < sequenceButtons.Length; i++)
        {
            ColorBlock colors = sequenceButtons[i].colors;
            colors.normalColor = (i == currentSequence[currentStep]) ? Color.yellow : Color.white;
            sequenceButtons[i].colors = colors;
        }
    }

    void ScanSuccess()
{
    Debug.Log("Scan Successful!");
    FindObjectOfType<PlayerInteract>().SendMessage("OnScanCompleted"); // Notify player script
    EndScan();
    // TODO: add success rewards/progression here
}

    void ScanFail()
    {
        Debug.Log("Scan Failed!");
        EndScan();
        // TODO: add failure penalty here
    }

    void EndScan()
    {
        isScanning = false;
        scannerUIPanel.SetActive(false);
        sequenceText.text = ""; // Clear sequence display

        for (int i = 0; i < sequenceButtons.Length; i++)
        {
            ColorBlock colors = sequenceButtons[i].colors;
            colors.normalColor = Color.white;
            sequenceButtons[i].colors = colors;
        }
    }

    // Wrapper methods for buttons (set these in the button OnClick())
    public void PressButton0() => OnButtonPressed(0);
    public void PressButton1() => OnButtonPressed(1);
    public void PressButton2() => OnButtonPressed(2);
    public void PressButton3() => OnButtonPressed(3);
    public void PressButton4() => OnButtonPressed(4);
    public void PressButton5() => OnButtonPressed(5);
    public void PressButton6() => OnButtonPressed(6);
    public void PressButton7() => OnButtonPressed(7);
    public void PressButton8() => OnButtonPressed(8);
    public void PressButton9() => OnButtonPressed(9);
}
