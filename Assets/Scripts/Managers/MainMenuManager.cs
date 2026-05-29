using PrimeTween;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.VFX;

namespace SR_MXM
{
    public class MainMenuManager : MonoBehaviour
    {
        public CanvasGroup optionsMenu;
        public CanvasGroup mainMenu;


        public event Action<float> updateSFXVol;
        public event Action<float> updateMusicVol;

        [SerializeField] private Slider SFXSlider;
        [SerializeField] private Slider MusicSlider;

        [SerializeField] private VisualEffect vfxBackGround;
        [SerializeField] private int degres;

        [SerializeField] private Gradient mainGradient;
        [SerializeField] private Gradient optionsGradient;

        [Header("Sound")]
        [SerializeField] private SoundData _enterMenuSFX;
        [SerializeField] private SoundData _menuMusic;
        [SerializeField] private SoundData _startGameSFX;
        private SoundBuilder sb;
        public static bool inventoryOpen = false;
        public static bool craftingOpen = false;
        public static bool pauseOpen = false;

        [SerializeField] private MissatgeGlobal _returnMenu;

        private void Start()
        {
       
            

            GameManager._instance.onPreUnloadScene += RotateVfx;

            SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_enterMenuSFX).WithRandomPitch().Play();
            sb = SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_menuMusic);
      
            

            sb.Play();

        }

        private void RotateVfx(string scene)
        {
            if (gameObject.scene.name == scene)
            {
                if (vfxBackGround != null) Tween.Rotation(vfxBackGround.transform, endValue: new Vector3(0,0, degres), duration: 0.49f);
            }
        }

        public void showOptions()
        {
            pauseOpen = true;
            mainMenu.blocksRaycasts = false;
            mainMenu.interactable = false;
            Tween.Alpha(mainMenu, duration: 0.5f, startValue: 1, endValue: 0f, useUnscaledTime: true);
            Tween.Alpha(optionsMenu, startValue:0, endValue: 1f, duration: 0.5f, useUnscaledTime: true);
            optionsMenu.blocksRaycasts = true;
            optionsMenu.interactable = true;
            SFXSlider.value = GameManager._instance.getSFXVol();
            MusicSlider.value = GameManager._instance.getMusicVol();
            if (vfxBackGround != null) vfxBackGround.SetGradient("Color", optionsGradient);
        }

        public void showMenu()
        {            
            optionsMenu.blocksRaycasts = false;
            optionsMenu.interactable = false;

            Tween.Alpha(optionsMenu, duration: 0.5f, startValue: 1, endValue: 0f, useUnscaledTime: true);
            Tween.Alpha(mainMenu, startValue: 0, endValue: 1f, duration: 0.5f, useUnscaledTime: true);

            mainMenu.blocksRaycasts = true;
            mainMenu.interactable = true;

            if (vfxBackGround != null) vfxBackGround.SetGradient("Color", mainGradient);
        }

        public void QuitGame()
        {
            Application.Quit();
        }

        public void ReturnMenu()
        {
            PlayerAttack.LockShoot(false);
            pauseOpen = false;
            Time.timeScale = 1f;
            _returnMenu?.Raise();


            GameManager._instance.setIsPaused(false);
            GameManager._instance.setInGame(false);
            GameManager._instance.LoadSceneWithLoadingScreen("Menu");


            SceneManager.UnloadSceneAsync("PauseAndOptions");
            

        }


        public void ContinuePlaying()
        {
            SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_startGameSFX).WithRandomPitch().Play();
            SoundManager.instance.StopSound(_menuMusic);
           // GameManager._instance.setInGame(true);
            GameManager._instance.setPlayingFromSave(true);
            GameManager._instance.LoadSceneWithLoadingScreen("InGame");

        }
        public void NewGame()
        {
            SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_startGameSFX).WithRandomPitch().Play();

          //  GameManager._instance.setInGame(true);
            GameManager._instance.setPlayingFromSave(false);
            SoundManager.instance.StopSound(_menuMusic);
            GameManager._instance.LoadSceneWithLoadingScreen("InGame");
        }
        public void Resume()
        {
            if (!inventoryOpen && !craftingOpen) {
                Time.timeScale = 1f;

                PlayerAttack.LockShoot(false);
            } else { 
                Time.timeScale = 0f; }
            pauseOpen = false;
            GameManager._instance.setIsPaused(false);
            GameManager._instance.setInGame(true);
            SceneManager.UnloadSceneAsync("PauseAndOptions");
            Debug.Log("SETISPAUSED A:" + GameManager._instance.getIsPaused());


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

        private void OnDestroy()
        {
            GameManager._instance.onPreUnloadScene -= RotateVfx;
        }
    }

}
