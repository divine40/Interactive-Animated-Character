using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "SampleScene"; // EXACT scene name in Build Settings
    [SerializeField] private SceneFader sceneFader;               // Reference to the SceneFader component

    // Called by Start button
    public void StartGame()
    {
        if (sceneFader != null)
        {
            // Use fade-out effect before loading scene
            sceneFader.FadeToScene(gameSceneName);
        }
        else
        {
            // Fallback: load scene instantly if fader not assigned
            SceneManager.LoadScene(gameSceneName);
        }
    }

    // Called by Quit button
    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();
    }
}
