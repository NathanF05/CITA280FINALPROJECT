using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Final (Above Ground)");
    }

    public void OpenCredits()
    {
        SceneManager.LoadScene("Credits");
    }
}
