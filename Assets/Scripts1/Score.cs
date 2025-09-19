using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Score : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioClip sound;
    public Text chanceTxt; 
    public Text scoreTxt;
    private int BestRecord;
    public Text Record;
    public static int score = 0;
    public static int chances = 3;
    public GameObject ball;
    public GameObject MenuPanel;
    private void OnCollisionEnter2D(Collision2D other)
    {
        SoundManager.Instance.PlaySound(sound);
        if(other.gameObject.tag == "Floor")
        {
            chances--;
            scoreTxt.text = "Your Score : " + score;
            if (chances <= 0)
            {
                Time.timeScale = 0;
                MenuPanel.SetActive(true);
                if (score > BestRecord)
                {
                    StreamWriter sw = new StreamWriter("D://Save/Game1.txt");
                    sw.WriteLine(score);
                    sw.Flush();
                    sw.Close();
                }
                chanceTxt.text = "Game Over!";
                return;
            }
            chanceTxt.text = "Your Chances : " + chances;
        }
        if( other.gameObject.tag == "Wall")
        {
            score++;
            scoreTxt.text = "Your Score : " + score;
            chanceTxt.text = "Your Chances : " + chances;
        }
    }
    void Start()
    {
        try
        {
            StreamReader sr = new StreamReader("D://Save/Game1.txt");
            BestRecord = int.Parse(sr.ReadLine());
            sr.Close();
            Record.text = "Your Best Record : " + BestRecord;
        }
        catch (Exception)  // نوع خطا
        {
            StreamWriter sw = new StreamWriter("D://Save/Game1.txt");
            sw.WriteLine(0);
            sw.Flush();
            sw.Close();
            BestRecord = 0;
            Record.text = "Your Best Record : " + BestRecord;
        }
        chanceTxt.text = "Play! Your chances are: " + chances;
        scoreTxt.text = "Your score : " + score;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Restart()
    {
        Time.timeScale = 1;
        score = 0;
        chances = 3;
        SceneManager.LoadScene("Game 1");
    }
    public void Quit()
    {
        Application.Quit();
        #if UNITY_EDITOR // پیش پردازش
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}