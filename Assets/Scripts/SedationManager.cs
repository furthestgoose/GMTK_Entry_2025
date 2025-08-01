using UnityEngine;
using UnityEngine.UI;

public class SedationMinigame : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject sedationPanel;
    public Slider timingSlider;
    public Image sweetSpot;
    public Sedation sedationSystem;

    [Header("Base Settings")]
    public float baseSliderSpeed = 2f;
    public float baseSweetSpotSize = 0.2f;
    public float sedationBoost = 0.15f;

    [Header("Audio")]
    public AudioSource audioSource;           
    public AudioClip passSound;              
    public AudioClip failSound;               

    private bool movingRight = true;
    private bool isPlaying = false;
    private float sweetSpotMin;
    private float sweetSpotMax;
    private int hazardLevel = 1;
    private float currentSliderSpeed;

    void Start()
    {
        Debug.Log("SedationMinigame Start() called - GameObject active and script enabled");
    }

    void Update()
    {
        if (!isPlaying) return;

        // Move the slider
        float value = timingSlider.value;
        value += (movingRight ? 1 : -1) * currentSliderSpeed * Time.deltaTime;

        if (value >= 1f) { value = 1f; movingRight = false; }
        else if (value <= 0f) { value = 0f; movingRight = true; }

        timingSlider.value = value;

        // Handle input
        if (Input.GetKeyDown(KeyCode.Space))
        {
            bool success = (value >= sweetSpotMin && value <= sweetSpotMax);

            if (success)
            {
                sedationSystem.sedationLevel = Mathf.Clamp01(sedationSystem.sedationLevel + sedationBoost);
                PlaySound(passSound);
            }
            else
            {
                sedationSystem.sedationLevel = Mathf.Clamp01(sedationSystem.sedationLevel - sedationBoost * 0.5f);
                PlaySound(failSound);
            }

            EndSedation();
        }
    }

    public void StartSedation(int hazard)
    {
        sedationPanel.SetActive(true);
        timingSlider.value = 0f;
        isPlaying = true;
        hazardLevel = hazard;
        movingRight = true;

        float difficultyMultiplier = 1f + (hazardLevel - 1) * 0.5f;
        currentSliderSpeed = baseSliderSpeed * difficultyMultiplier;

        float newSweetSpotSize = baseSweetSpotSize / difficultyMultiplier;
        sweetSpotMin = 0.5f - (newSweetSpotSize / 2f);
        sweetSpotMax = 0.5f + (newSweetSpotSize / 2f);

        RectTransform sweetSpotRect = sweetSpot.GetComponent<RectTransform>();
        sweetSpotRect.anchorMin = new Vector2(sweetSpotMin, sweetSpotRect.anchorMin.y);
        sweetSpotRect.anchorMax = new Vector2(sweetSpotMax, sweetSpotRect.anchorMax.y);

        Debug.Log($"Started Sedation Minigame (Hazard {hazardLevel}): SliderSpeed={currentSliderSpeed}, SweetSpot={sweetSpotMin}-{sweetSpotMax}");
    }

    public void EndSedation()
    {
        sedationPanel.SetActive(false);
        isPlaying = false;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
