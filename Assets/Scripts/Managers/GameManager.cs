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

        [SerializeField] private float SFXvol;
        [SerializeField] private float Musicvol;
        [SerializeField] CanvasGroup loadingCanvas;
        private bool loading = false;

        [Header("Save Data")]
        [SerializeField]
        private SaveGame gameData;

        public Transform shardPool;

        private string saveFilePath;

        public event Action<int> updateShards;
        public event Action<string> onPreUnloadScene;

        [Header("Pool de Shards Global")]
        [SerializeField] private GameObject shardPrefab;
        private Pool _globalShardPool;

        [SerializeField] InputActionReference pause;

        private bool isPaused = false;

        private bool isInGame = false;

        public int ShardsCount
        {
            get
            {
                if (gameData != null)
                {
                    return gameData.shardsCount;
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                if (gameData != null)
                {
                    gameData.shardsCount = value;
                }
            }
        }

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

            LoadGameData();
            Debug.Log("GAMEMANAGER CREAT");
           // Debug.Log(saveFilePath);

            _globalShardPool = new Pool(shardPrefab, 50, expandable: true, shardPool);
            pause.action.performed += Pause;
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

        public void SaveGameData()
        {
            if (gameData == null)
            {
                Debug.LogError("NO S'HA POGUT GUARDAT NO HI HA GAMEDATA.");
                return;
            }

          
            string json = JsonUtility.ToJson(gameData, true);

          
            File.WriteAllText(saveFilePath, json);

            Debug.Log("SHARDS GUARDADES (JSON): " + ShardsCount);
        }

        public void LoadGameData()
        {
            if (gameData == null)
            {
                Debug.LogError("NO SAVE FILE FOUNDD.");
                return;
            }

            if (File.Exists(saveFilePath))
            {
             
                string json = File.ReadAllText(saveFilePath);

               
                JsonUtility.FromJsonOverwrite(json, gameData);

                
                updateShards?.Invoke(ShardsCount);
                Debug.Log("SHARDS CARREGADES (JSON): " + ShardsCount);
            }
            else
            {
              
                ShardsCount = 0;
                Debug.Log("CREANT ARXIU GUARDAT.");
            }
        }

        public void ResetScore()
        {
            ShardsCount = 0;

            
            if (File.Exists(saveFilePath))
            {
                File.Delete(saveFilePath);
            }

            updateShards?.Invoke(ShardsCount);
            Debug.Log("SHARD RESET (JSON DELETED)");
        }

        public bool SpendShards(int amount)
        {
            if (ShardsCount >= amount)
            {
                ShardsCount -= amount;
                Debug.Log("Shards actuals: " + ShardsCount);

                updateShards?.Invoke(ShardsCount);
                SaveGameData();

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
        }

        public bool getIsPaused()
        {
           return isPaused;
        }

        public void setIsPaused(bool paused)
        {
            isPaused = paused;
        }

        public void setSFXVol(float vol)
        {
            SFXvol = vol;
            aMixer.SetFloat("SFXVolume", Mathf.Log10(SFXvol) * 20);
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
                    SceneManager.LoadScene("PauseAndOptions", LoadSceneMode.Additive);
                    Time.timeScale = 0f;
                    isPaused = true;
                }
                else
                {
                    SceneManager.UnloadSceneAsync("PauseAndOptions");
                    Time.timeScale = 1f;
                    isPaused = false;
                }
            }
        }

        public void ToggleFullscreen()
        {
            Screen.fullScreen = !Screen.fullScreen;
        }
        

       
    }
}

    
