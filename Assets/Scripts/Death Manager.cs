using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreenManager : MonoBehaviour
{
    public void RetryPreviousDay()
    {
        int previousSceneIndex = PlayerPrefs.GetInt("PreviousScene", 0);
        SceneManager.LoadScene(previousSceneIndex);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu"); // Replace with your main menu scene name
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
