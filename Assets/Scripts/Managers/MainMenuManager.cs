using UnityEngine;
using UnityEngine.SceneManagement;

namespace SR_MXM
{
    public class MainMenuManager : MonoBehaviour
    {
        public GameObject optionsMenu;
        public GameObject mainMenu;

        public void showOptions()
        {
            mainMenu.SetActive(false);
            optionsMenu.SetActive(true);
        }

        public void showMenu()
        {
            mainMenu.SetActive(true);
            optionsMenu.SetActive(false);
        }

        public void QuitGame()
        {
            Application.Quit();
        }

        public void PlayGame()
        {
            SceneManager.LoadScene("EnemyHell");
        }
    }

}
