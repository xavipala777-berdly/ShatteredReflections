using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    public static GameManager Instance => _instance;

    private int _shardsCount;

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
        if (!_instance == null)
        {
            Destroy(gameObject);
            Debug.Log("JA CREAT");
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {

        SceneManager.LoadScene("Menu");

    }

    public void SetShards(int valor) => _shardsCount = valor;

    public void increaseShards(int valor) => _shardsCount += valor;


}
