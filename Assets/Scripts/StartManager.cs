using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartManager : MonoBehaviour
{   
    public TMP_InputField usernameInput;
    public static StartManager Instance;
    public string playerName;

    // Varsayılan hız (Orta seviye: 3.5f)
    public float difficultySpeed = 3.5f; 

    private void Awake() 
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Ana Menü sahnesine (Index 0) her dönüldüğünde yeni InputField'ı bulur
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex == 0)
        {
            usernameInput = FindObjectOfType<TMP_InputField>();
            if (usernameInput != null && !string.IsNullOrEmpty(playerName))
            {
                usernameInput.text = playerName;
            }
        }
    }

    public void StartGame()
    { 
        if (SetPlayerName())
        {
            // Index 1 olan sahneyi yükler:
            SceneManager.LoadScene(1);   
        }
    }

    public void StartBestScore()
    {
        SceneManager.LoadScene(2);
    }

    public bool SetPlayerName()
    {
        // Önce usernameInput kutusunun kendisi null mı diye kontrol ediyoruz
        if (usernameInput != null && !string.IsNullOrWhiteSpace(usernameInput.text))
        {
            playerName = usernameInput.text;
            return true;
        }
        else
        {
            return false;
        } 
    }

    // Butonlara bağlanacak zorluk metotları:
    public void SetEasy()
    {
        difficultySpeed = 2.0f;
    }

    public void SetMedium()
    {
        difficultySpeed = 3.5f;
    }

    public void SetHard()
    {
        difficultySpeed = 5.5f;
    }
}
