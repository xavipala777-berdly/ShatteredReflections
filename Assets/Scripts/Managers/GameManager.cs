using PrimeTween;
using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SR_MXM {

    public class GameManager : MonoBehaviour
    {
        public static GameManager _instance;

        [SerializeField] private AudioMixer aMixer;

        [SerializeField] private float SFXvol = 1f;
        [SerializeField] private float Musicvol = 1f;
        [SerializeField] CanvasGroup loadingCanvas;
        private bool loading = false;

        [Header("Save Data")]
        [SerializeField]
        public SaveGame gameData;
        public bool playingFromSave { get; private set;}
        public Transform shardPool;

        private string saveFilePath;
        public CheckPoint LastCheckpointChecked;

        public event Action<int> updateShards;
        public event Action<string> onPreUnloadScene;

        [Header("Pool de Shards Global")]
        [SerializeField] private GameObject shardPrefab;
        private Pool _globalShardPool;

        [SerializeField] InputActionReference pause;

        private bool isPaused = false;



        private bool isInGame = false;

        public int ShardsCount { get; private set; }


        /////////CHEATS
        public void YummersShards()
        {
            AddShards(6767);
        }
        /////////CHEATS

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Debug.Log("JA CREAT");
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
            
           
            saveFilePath = Path.Combine(Application.persistentDataPath, "savegame.json");
            playingFromSave = false;
            _globalShardPool = new Pool(shardPrefab, 50, expandable: true, shardPool);
            pause.action.performed += Pause;
            float volInici;
            if (aMixer.GetFloat("SFXVolume", out volInici))
            {
                aMixer.SetFloat("SFXVolume", Mathf.Log10(volInici) * 20);
            }
            if (aMixer.GetFloat("MusicVolume", out volInici))
            {
                aMixer.SetFloat("MusicVolume", Mathf.Log10(volInici) * 20);
            }


        }

        public void AddShards(int amount)
        {
            ShardsCount += amount;
            Debug.Log("Shards actuals: " + ShardsCount);
            updateShards?.Invoke(ShardsCount);
            Debug.Log("INVOCO CON " + ShardsCount);

           // SaveGameData();
        }

        public GameObject GetShardFromPool()
        {
            return _globalShardPool.Get();
        }

        public void SaveGameData(CheckPoint c)
        {
            LastCheckpointChecked = c;
            if (gameData == null)
            {
                Debug.LogError("NO S'HA POGUT GUARDAT NO HI HA GAMEDATA.");
                return;
            }
            if (gameData.UpdateSavedGame())
            {
                Debug.Log("Save true");
                string json = JsonUtility.ToJson(gameData, true);
                File.WriteAllText(saveFilePath, json);

                Debug.Log("SHARDS GUARDADES (JSON): " + ShardsCount);
            }          
            
        }
        public void setPlayingFromSave(bool state)
        {
            playingFromSave = state;
            if (state) LoadGameData();
            else ResetGameData();
        }

        private void ResetGameData()
        {
            ShardsCount = 0;
            updateShards?.Invoke(ShardsCount);
            gameData.shardsCount = 0;
            
            gameData.run = new RunSave();
            gameData.run.checkpointId = -1;
            gameData.unlockedSpellsIndex = new();
            gameData.unlockedSpellsIndex.AddRange(new int[] { 0, 1, 2 });
        }

        public void LoadGameData()
        {
            if (gameData == null)
            {
                Debug.LogError("NO SAVE FILE FOUND.");
                return;
            }

            if (File.Exists(saveFilePath))
            {

                string json = File.ReadAllText(saveFilePath);
                JsonUtility.FromJsonOverwrite(json, gameData);
                ShardsCount = gameData.shardsCount;
            }
            else
            {
              
                ShardsCount = 0;
                Debug.Log("CREANT ARXIU GUARDAT.");
            }
        }

        public bool SpendShards(int amount)
        {
            if (ShardsCount >= amount)
            {
                ShardsCount -= amount;
                Debug.Log("Shards actuals: " + ShardsCount);

                updateShards?.Invoke(ShardsCount);
                //SaveGameData();

                return true;
            }
            else
            {
                Debug.Log("Shards insuficients");
                return false;
            }
        }

        public int getShards()
        {
            return ShardsCount;
        }

       

        public void setInGame(bool playing)
        {
            isInGame = playing;
            if (playing)
            {
                Cursor.visible = false;
            }
            else
            {
                Cursor.visible = true;
            }
        }

        public bool getIsPaused()
        {
           return isPaused;
        }

        public void setIsPaused(bool paused)
        {
            isPaused = paused;
        }

        public float getSFXVol()
        {
            return SFXvol;
        }
        public void setSFXVol(float vol)
        {
            SFXvol = vol;
            aMixer.SetFloat("SFXVolume", Mathf.Log10(SFXvol) * 20);
        }

        public float getMusicVol()
        {
            return Musicvol;
        }

        public void setMusicVol(float vol)
        {
            Musicvol = vol;
            aMixer.SetFloat("MusicVolume", Mathf.Log10(Musicvol) * 20);
        }

        public void LoadScene(string sceneName)
        {
            string currentScene = SceneManager.GetActiveScene().name;
            onPreUnloadScene?.Invoke(currentScene);
            SceneManager.LoadScene(sceneName);
        }
        public void LoadSceneWithLoadingScreen(string sceneName)
        {
            SceneAsyncLoading(sceneName);
        }
        private async void SceneAsyncLoading(string sceneName)//, bool unloadAll = true)
        {
            if (loading) return;
            loading = true;
            string currentScene = SceneManager.GetActiveScene().name;
            onPreUnloadScene?.Invoke(currentScene);
            loadingCanvas.blocksRaycasts = true;
            await Tween.Alpha(loadingCanvas, duration: 0.5f, startValue: 0, endValue: 1, useUnscaledTime: true);
            
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            asyncLoad.allowSceneActivation = false;

            while (asyncLoad.progress < 0.9f)
            {
                await Awaitable.EndOfFrameAsync();
            }
            asyncLoad.allowSceneActivation = true;

            while (!asyncLoad.isDone) await Awaitable.EndOfFrameAsync();
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(sceneName));

            print(currentScene);
            AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(currentScene);
            while (!asyncUnload.isDone) await Awaitable.EndOfFrameAsync();

            await Tween.Alpha(loadingCanvas, duration: 1f, startValue: 1, endValue: 0, useUnscaledTime: true);
            loadingCanvas.blocksRaycasts = false;
            loading = false;
        }
        public void LoadAdditiveScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
        }

        public void Pause(InputAction.CallbackContext context)
        {

            Debug.Log("MAMAMAMAM");
            if (isInGame)
            {
                if (!isPaused)
                {
                    MainMenuManager.pauseOpen = true;
                    SceneManager.LoadScene("PauseAndOptions", LoadSceneMode.Additive);
                    Time.timeScale = 0f;
                    isPaused = true;
                    PlayerAttack.LockShoot(true);
                    Cursor.visible = true;
                }
                else
                {
                    if (!MainMenuManager.inventoryOpen && !MainMenuManager.craftingOpen)
                    {
                        Time.timeScale = 1f;
                        PlayerAttack.LockShoot(false);
                        Cursor.visible = true;
                    }
                    else
                    {
                        Time.timeScale = 0f;
                        Cursor.visible = false;
                    }
                    MainMenuManager.pauseOpen = false;
                    isPaused = false;
                    isInGame = false;
                    Cursor.visible = false;
                    this.setInGame(true);
                    this.setIsPaused(false);
                    SceneManager.UnloadSceneAsync("PauseAndOptions");
                    
                }
            }
        }

        public void ToggleFullscreen()
        {
            Screen.fullScreen = !Screen.fullScreen;
        }


    }
}

    
