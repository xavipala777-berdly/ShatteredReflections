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
            GameManager._instance.setInGame(true);
            SceneManager.LoadScene("EnemyAndDialog");
        }

        public void Resume()
        {
            Time.timeScale = 1f;
            SceneManager.UnloadSceneAsync("PauseAndOptions");
            GameManager._instance.setIsPaused(false);


        }

        public void ToggleFullScreen()
        {
            GameManager._instance.ToggleFullscreen();
        }
    }

}
