using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SR_MXM
{
    public class MainMenuManager : MonoBehaviour
    {
        public GameObject optionsMenu;
        public GameObject mainMenu;

        public event Action<float> updateSFXVol;
        public event Action<float> updateMusicVol;

        [SerializeField] private Slider SFXSlider;
        [SerializeField] private Slider MusicSlider;

        private void Start()
        {
            GameManager._instance.setSFXVol(0.001f);
            GameManager._instance.setMusicVol(0.001f);
        }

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
            GameManager._instance.LoadSceneWithLoadingScreen("testingtmp");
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

        public void ChangeSFXVolume() //PREGUNTAR HACER CON EVENTOS PQ EL MENUMANAGER YA NO ES SINGLETONE
        {
            GameManager._instance.setSFXVol(SFXSlider.value);
            
        }
        public void ChangeMusicVolume()
        {
            GameManager._instance.setMusicVol(MusicSlider.value);
        }
    }

}
