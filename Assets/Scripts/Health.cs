using UnityEngine;

public class Sedation : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform sedationIndicator; // The triangle indicator

    [Header("Sedation Settings")]
    [Range(0f, 1f)]
    public float sedationLevel = 0f; // 0 = no sedation, 1 = fully sedated
    public float sedationDecayRate = 0.02f; // Rate at which sedation decreases per second

    [Header("Positions")]
    public float minX = -454.9f; // X position for 0% sedation
    public float maxX = -161f;  // X position for 100% sedation
    public float fixedY = 239.2f; // Y position remains constant

    void Update()
    {
        // Sedation naturally depletes over time
        sedationLevel = Mathf.Clamp01(sedationLevel - (sedationDecayRate * Time.deltaTime));

        UpdateSedationIndicator();
    }

    void UpdateSedationIndicator()
    {
        // Lerp between minX and maxX based on sedation level
        float newX = Mathf.Lerp(minX, maxX, sedationLevel);

        // Apply new position (Y stays constant)
        sedationIndicator.localPosition = new Vector3(newX, fixedY, sedationIndicator.localPosition.z);
    }
}
