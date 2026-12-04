using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public void Exit()
    {
        Application.Quit();
    }
    public void startGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
