using SR_MXM;
using UnityEngine;

public class GameOverMenuManager : MonoBehaviour
{
    public void RestartGame()
    {
        GameManager._instance.LoadScene("testingtmp");
    }
    public void MainMenu()
    {
        GameManager._instance.LoadScene("Menu");
    }
}
