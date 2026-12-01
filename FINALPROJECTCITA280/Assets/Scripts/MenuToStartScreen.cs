using UnityEngine;
using UnityEngine.SceneManagement;


public class MenuToStartScreen : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
    }
    public void MenuTransition()
    {
        Debug.Log("Back button clicked!");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("StartScreen");
    }
}