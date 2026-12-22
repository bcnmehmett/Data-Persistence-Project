using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro; 
using System.IO;
using System.Linq; // MIGRATED: New Input System namespace

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    public Text username;
    public Text bestPoint;
    public GameObject GameOverText;

    private bool m_Started = false;
    private int m_Points;
    private int best_point;

    private bool m_GameOver = false;

    [HideInInspector]
    public List<int> point_list = new List<int>();

    // MIGRATED: InputAction replaces Input.GetKeyDown(KeyCode.Space)
    private InputAction m_LaunchAction;


    // MIGRATED: bind the Space key as a button action
    void Awake()
    {
        m_LaunchAction = new InputAction("Launch", InputActionType.Button, "<Keyboard>/space");
    }

    // MIGRATED: enable the action while the component is active
    void OnEnable()
    {
        m_LaunchAction.Enable();
    }

    // MIGRATED: disable the action when the component is inactive
    void OnDisable()
    {
        m_LaunchAction.Disable();
    }

    // Start is called before the first frame update
    void Start()
    {  
        if (StartManager.Instance != null)
        {
            username.text = StartManager.Instance.playerName;
        }

        // Oyun başlayınca en iyi puanı çekelim
        LoadBestPoint();
        bestPoint.text = "Best Point: " + best_point.ToString();

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);

        int[] pointCountArray = new [] {1,1,2,2,5,5};
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (m_LaunchAction.WasPressedThisFrame()) // MIGRATED: was Input.GetKeyDown(KeyCode.Space)
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);

                // seviye ayarlama
                float launchSpeed = StartManager.Instance != null ? StartManager.Instance.difficultySpeed : 3.5f;
                Ball.AddForce(forceDir * launchSpeed, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (m_LaunchAction.WasPressedThisFrame()) // MIGRATED: was Input.GetKeyDown(KeyCode.Space)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        ScoreText.text = $"Score : {m_Points}";
    }

    public void GameOver()
    {
        m_GameOver = true;
        // Puanı kalıcı olarak kaydet
        SavePoint();
        GameOverText.SetActive(true);
    }

    public void SavePoint()
    {    
        point_list.Add(m_Points);
        point_list.Sort(); // küçükten büyüğe listelendi.
        if (point_list.Count > 3)
        {
            // listedeki en düşük puanı sil:
            //point_list.Remove(point_list.Min());
            point_list.RemoveAt(0); 
        } 
        
        SaveData data = new SaveData();
        data.bestPoints = point_list;  
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json); 
    }

    public void LoadBestPoint()
    {
        // JSON'dan veri okuma:
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path)) // yerelde kayıt var mı?
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data.bestPoints != null && data.bestPoints.Count > 0)
            {
                point_list = data.bestPoints;
                point_list.Sort();
                // küçükten büyüğe sıralı olduğu için en yüksek eleman son elemandır
                best_point = point_list[point_list.Count - 1];
            }
            else
            {
                point_list = new List<int>();
                best_point = 0;
            }
 
            
        }
        else // yoksa
        {
            best_point = 0;
        }
    }
}

[System.Serializable]
class SaveData
{
    public List<int> bestPoints = new List<int>();

}
