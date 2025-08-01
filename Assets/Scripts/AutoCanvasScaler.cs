using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasScaler))]
public class AutoCanvasScaler : MonoBehaviour
{
    [Tooltip("The reference resolution your UI was designed for (e.g. 1920x1080).")]
    public Vector2 referenceResolution = new Vector2(1920, 1080);

    [Tooltip("Match 0 = width, 1 = height, 0.5 = balanced scaling.")]
    [Range(0f, 1f)]
    public float matchWidthOrHeight = 0.5f;

    private CanvasScaler scaler;

    void Awake()
    {
        scaler = GetComponent<CanvasScaler>();
        ApplyScaling();
    }

    void ApplyScaling()
    {
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = referenceResolution;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = matchWidthOrHeight;
    }

    void Update()
    {
        // Continuously apply scaling in case resolution changes at runtime
        ApplyScaling();
    }
}
