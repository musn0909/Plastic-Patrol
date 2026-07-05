using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    public void Retry()
    {
        SceneManager.LoadScene("Beach");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MAIN");
    }
}