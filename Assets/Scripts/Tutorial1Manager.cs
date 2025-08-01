using UnityEngine;
using TMPro;
using System.Collections;

public class Tutorial1Manager : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public PlayerInteract playerInteract;
    public Sedation sedationSystem;
    public ScannerMiniGame scannerMiniGame;
    public ExtractorMachine extractorMachine;
    public DNASequencerMiniGame sequencerMiniGame;
    public VitalMonitor vitalMonitor;              
    public GeneticMutationMachine mutationMachine;   

    public TextMeshProUGUI tutorialText;
    public GameObject continuePrompt;

    private int tutorialStep = 0;
    private bool waitingForInput = false;

    private Renderer highlightedRenderer;
    private Color originalColor;

    void Start()
    {
        tutorialText.text = "Welcome to the tutorial!";
        continuePrompt.SetActive(true);
        playerMovement.enabled = false;
        playerInteract.enabled = false;
        waitingForInput = true;
    }

    void Update()
    {
        if (waitingForInput && Input.GetKeyDown(KeyCode.E))
        {
            waitingForInput = false;
            continuePrompt.SetActive(false);
            NextStep();
        }
    }

    void NextStep()
    {
        tutorialStep++;

        switch (tutorialStep)
        {
            case 1:
                tutorialText.text = "Use WASD or Arrow Keys to move.";
                playerMovement.enabled = true;
                StartCoroutine(WaitForMovement());
                break;

            case 2:
                tutorialText.text = "Great! Walk to the Sedation Machine and press E.";
                playerInteract.enabled = true;
                HighlightMachine("Sedation Machine");
                StartCoroutine(WaitForInteraction("Sedation Machine"));
                break;

            case 3:
                tutorialText.text = "This is the Sedation Machine. Keep sedation stable to stay alive!";
                sedationSystem.sedationLevel = 1f;
                WaitForContinue();
                break;

            case 4:
                tutorialText.text = "Now, extract a DNA sample. Go to the DNA Extractor and press E.";
                HighlightMachine("DNA Extractor");
                StartCoroutine(WaitForInteraction("DNA Extractor"));
                break;

            case 5:
                tutorialText.text = "Good job! Now, examine DNA using the DNA Sequencer.";
                HighlightMachine("DNA Sequencer");
                StartCoroutine(WaitForInteraction("DNA Sequencer"));
                break;

            case 6:
                tutorialText.text = "Great! Finally, let's scan hazards. Walk to the Scanner and press E.";
                HighlightMachine("Scanner");
                StartCoroutine(WaitForInteraction("Scanner"));
                break;

            case 7: // Vital Monitor Step
                if (vitalMonitor != null)
                {
                    tutorialText.text = "This is the Vital Monitor. It tracks stress spikes that can drop sedation.";
                    HighlightMachine("Vital Monitor");
                    StartCoroutine(WaitForInteraction("Vital Monitor"));
                }
                else { NextStep(); }
                break;

            case 8: // Trigger stress spike
                tutorialText.text = "Watch closely: a stress spike is about to occur. React quickly by pressing SPACE!";
                StartCoroutine(TriggerStressSpikeTutorial());
                break;

            case 9: // Explain failure consequence
                tutorialText.text = "If you miss a stress spike, sedation will drop!\nIf sedation reaches 0, you fail.";
                WaitForContinue();
                break;

            case 10: // Mutation Machine
                if (mutationMachine != null)
                {
                    tutorialText.text = "Now, let's cure a mutation. Go to the Mutation Machine and press E.";
                    HighlightMachine("Mutation Machine");
                    StartCoroutine(WaitForInteraction("Mutation Machine"));
                }
                else { NextStep(); }
                break;

            case 11:
                tutorialText.text = "Inside the Mutation Machine, solve the puzzle to cure DNA mutations.";
                WaitForContinue();
                break;

            case 12:
                tutorialText.text = "Perfect! You've learnt all the basics.";
                WaitForContinue();
                break;

            case 13:
                tutorialText.text = "Tutorial complete! Returning to main menu...";
                StartCoroutine(EndTutorial());
                break;
        }
    }

    // Wait for continue input
    private void WaitForContinue() => StartCoroutine(WaitForContinueRoutine());
    private IEnumerator WaitForContinueRoutine()
    {
        continuePrompt.SetActive(true);
        waitingForInput = true;
        yield return null;
    }

    // Wait for player to move
    IEnumerator WaitForMovement()
    {
        Vector3 startPos = playerMovement.transform.position;
        yield return new WaitUntil(() => Vector3.Distance(startPos, playerMovement.transform.position) > 1f);
        NextStep();
    }

    // Wait for interaction with machine
    IEnumerator WaitForInteraction(string machineName)
    {
        yield return new WaitUntil(() => playerInteract != null && playerInteract.GetLastInteractedMachineName() == machineName);
        RemoveHighlight();
        NextStep();
    }

    // Highlight machine
    void HighlightMachine(string machineName)
    {
        RemoveHighlight();
        GameObject machine = GameObject.Find(machineName);
        if (machine != null)
        {
            Renderer rend = machine.GetComponent<Renderer>();
            if (rend != null)
            {
                highlightedRenderer = rend;
                originalColor = rend.material.color;
                rend.material.color = Color.yellow;
            }
        }
    }

    void RemoveHighlight()
    {
        if (highlightedRenderer != null)
        {
            highlightedRenderer.material.color = originalColor;
            highlightedRenderer = null;
        }
    }

    // Stress Spike Tutorial
    IEnumerator TriggerStressSpikeTutorial()
    {
        yield return new WaitForSeconds(2f);
        vitalMonitor.OpenVitalMonitor();
        vitalMonitor.SendMessage("TriggerStressEvent", SendMessageOptions.DontRequireReceiver);
        yield return new WaitUntil(() => !IsStressActive());
        NextStep();
    }

    private bool IsStressActive()
    {
        return (bool)vitalMonitor.GetType().GetField("stressActive", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(vitalMonitor);
    }

    // End Tutorial
    IEnumerator EndTutorial()
    {
        yield return new WaitForSeconds(3f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
