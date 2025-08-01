using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Start Button - Loads the first gameplay scene (e.g., Day 1)
    public void StartGame()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1); // Loads next scene in Build Order
    }

    // About Button - Loads an "About" scene
    public void LoadAbout()
    {
        SceneManager.LoadScene("About"); // Make sure "About" scene is added to Build Settings
    }

    // Tutorials Button - Loads the first tutorial scene
    public void LoadTutorials()
    {
        SceneManager.LoadScene("Tutorial_1");
    }

    public void QuitGame()
    {
        Debug.Log("Game Quit");
        Application.Quit();
    }
}
