using UnityEngine;
using UnityEngine.SceneManagement;

public class WinMenu : MonoBehaviour
{
    public void PlayAgain()
    {
        SceneManager.LoadScene("Beach");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MAIN");
    }
}