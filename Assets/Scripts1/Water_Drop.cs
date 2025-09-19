using System;
using System.Collections;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Water_Drop : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject Drop;
    public static int score = 0;
    public static int chances = 3;
    public static int BestRecord;
    public Text Record;
    public Text scoreTxt;
    public Text chancesTxt;
    public GameObject MenuPanel;
    void Start()
    {
        try
        {
            StreamReader sr = new StreamReader("D://Save/Game2.txt");
            BestRecord = int.Parse(sr.ReadLine());
            sr.Close();
            Record.text = "Your Best Record : " + BestRecord;
        }
        catch (Exception)
        {
            StreamWriter sw = new StreamWriter("D://Save/Game2.txt");
            sw.WriteLine(0);
            sw.Flush();
            sw.Close();
            BestRecord = 0;
            Record.text = "Your Best Record : " + BestRecord;
        }
        StartCoroutine(Create_Drop());
        chancesTxt.text = "Play! Your Chances Are: " + chances;
        scoreTxt.text = "Your Score : " + score;
    }

    // Update is called once per frame
    void Update()
    {
        if (chances > 0)
        {
            chancesTxt.text = "Your Chances : " + chances;
            scoreTxt.text = "Your Score : " + score;
        }
        if (chances <= 0)
        {
            //subMenuPanel.SetActive(!subMenuPanel.activeSelf);
            MenuPanel.SetActive(true);
            chancesTxt.text = "Game Over!";
        }
    }
    IEnumerator Create_Drop()
    {
        while (true)
        {
            float x = UnityEngine.Random.Range(-11.3f, 11.6f);
            Vector3 v3 = new Vector3(x, 2.7f,0f);
            Instantiate(Drop,v3,Quaternion.identity); //ساخت نمونه
            yield return new WaitForSeconds(3);
        }
    }
    public void Restart()
    {
        Time.timeScale = 1;
        score = 0;
        chances = 3;
        SceneManager.LoadScene("Game 2");
    }
    public void Quit()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
