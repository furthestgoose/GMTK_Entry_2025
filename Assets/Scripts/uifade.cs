using UnityEngine;
using TMPro; // for TextMeshPro
using System.Collections;

public class UIFade : MonoBehaviour
{
    public TextMeshProUGUI uiText;
    public float fadeDuration = 1f;

    private void Start()
    {
        // Start fade in as example
        StartCoroutine(FadeText(0f, 1f)); 
    }

    public IEnumerator FadeText(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;
        Color c = uiText.color;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / fadeDuration);
            uiText.color = new Color(c.r, c.g, c.b, alpha);
            yield return null;
        }
        // Ensure final alpha is set
        uiText.color = new Color(c.r, c.g, c.b, endAlpha);
    }
    public void FadeOut() 
    {
        StartCoroutine(FadeText(1f, 0f));
    }
}
