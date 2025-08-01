using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeController : MonoBehaviour
{
    public Image fadeImage;              // Black fullscreen image
    public TextMeshProUGUI fadeText;    // Text to show during transition
    public float fadeDuration = 1f;     // Duration to fade in/out
    public float textDisplayTime = 2f;  // How long the text stays visible

    void Start()
    {
        // Start fully transparent
        SetAlpha(0);
        fadeText.alpha = 0;
        fadeText.gameObject.SetActive(false);
    }

    public void FadeToScene(string sceneName, string message)
    {
        fadeImage.gameObject.SetActive(true); // Ensure the image is enabled
        fadeImage.raycastTarget = true;  
        StartCoroutine(FadeSequence(sceneName, message));
    }

    private IEnumerator FadeSequence(string sceneName, string message)
    {
        // Fade to black
        yield return StartCoroutine(Fade(0f, 1f));

        // Show text
        fadeText.text = message;
        fadeText.gameObject.SetActive(true);
        yield return StartCoroutine(FadeText(0f, 1f));

        // Wait while showing text
        yield return new WaitForSeconds(textDisplayTime);

        // Fade out text
        yield return StartCoroutine(FadeText(1f, 0f));
        fadeText.gameObject.SetActive(false);

        // Load new scene 
        yield return SceneManager.LoadSceneAsync(sceneName);

        // Fade back from black
        yield return StartCoroutine(Fade(1f, 0f));
        fadeImage.raycastTarget = false;
fadeImage.gameObject.SetActive(false);
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / fadeDuration);
            SetAlpha(alpha);
            yield return null;
        }
        SetAlpha(endAlpha);
    }

    private IEnumerator FadeText(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / fadeDuration);
            fadeText.alpha = alpha;
            yield return null;
        }
        fadeText.alpha = endAlpha;
    }

    private void SetAlpha(float alpha)
    {
        Color c = fadeImage.color;
        c.a = alpha;
        fadeImage.color = c;
    }
}
