using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashScreen : MonoBehaviour
{
    [Header("Settings")]
    public float delay = 3f;          // Time before loading next scene
    public string sceneName = "Game"; // Your Game scene name

    void Start()
    {
        Invoke(nameof(LoadScene), delay);
    }

    void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}