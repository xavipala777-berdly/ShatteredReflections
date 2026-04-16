using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    public static GameManager _instance;

    

    private int _shardsCount;

    private string shardsKey = "playerShards"; //Futuro: Pasar a JSON

    public event Action<int> updateShards;

    public int ShardsCount
    {
        get => _shardsCount;
        
        set
        {
             
                _shardsCount = value;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Debug.Log("JA CREAT");
            Destroy(gameObject);
           
           
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        LoadGameData();
        Debug.Log("GAMEMANAGER CREAT");
    }



    private void Start()
    {

       // SceneManager.LoadScene("Menu");

    }

    public void AddShards(int amount)
    {
        _shardsCount += amount;
        Debug.Log("Shards actuals: " + _shardsCount);
        updateShards?.Invoke(_shardsCount);


        SaveGameData();
    }

    public void SaveGameData()
    {
     
        PlayerPrefs.SetInt(shardsKey, _shardsCount);


        PlayerPrefs.Save();
        Debug.Log("SHARDS GUARDADES: " + _shardsCount);
    }

    public void LoadGameData()
    {
        
        if (PlayerPrefs.HasKey(shardsKey))
        {
           int  _shardsLoad = PlayerPrefs.GetInt(shardsKey);
            AddShards(_shardsLoad);
            Debug.Log("SHARDS CARREGADES: " + _shardsLoad);
        }
        else
        {
            _shardsCount = 0;
        }
    }

    public void ResetScore()
    {
        _shardsCount = 0;
        PlayerPrefs.DeleteKey(shardsKey); 
        Debug.Log("SHARD RESET");
    }

    public bool SpendShards(int amount)
    {
        if (_shardsCount >= amount)
        {
            _shardsCount -= amount;
            Debug.Log("Shards actuals: " + _shardsCount);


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
        return _shardsCount;
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }





}
