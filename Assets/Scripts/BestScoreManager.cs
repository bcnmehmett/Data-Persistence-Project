using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BestScoreManager : MonoBehaviour
{

    public TMP_Text bestPoints;

    private List<int> listPoints = new List<int>();

    void Start()
    {
        LoadBestScore();
        //bestPoints.text = "Best Point: " + best_point;
        if (listPoints != null && listPoints.Count > 0)
        {
            listPoints.Reverse();
            // listele
            foreach (var item in listPoints)
            {
                bestPoints.text += item.ToString() + "\n";
            }
        }
    } 
    public void LoadBestScore()
    {
        // Kayıtlı veriyi oku:
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data != null)
            {
                listPoints = data.bestPoints;
            }
        }
        else
        {
            bestPoints.text = "Henüz bir kayıt oluşmamıştır!";
        }
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
