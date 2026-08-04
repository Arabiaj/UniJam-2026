using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class PlaytimeDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshPro playtimeText;
    

    void Update()
    {
        float totalSeconds = Time.time;

        TimeSpan timeSpan = TimeSpan.FromSeconds(totalSeconds);

        string formattedTime = timeSpan.ToString(@"hh\:mm\:ss");
        playtimeText.text = "Good Job!\nTime: " + formattedTime;
    }

    private void Awake()
    {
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

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        float finalSeconds = Time.time;
        TimeSpan finalSpan = TimeSpan.FromSeconds(finalSeconds);
        string finalFormatted = finalSpan.ToString(@"hh\:mm\:ss");
        var finishObj = GameObject.FindGameObjectWithTag("Finish");
        if (finishObj == null) return;
        var tmp = finishObj.GetComponent<TextMeshProUGUI>();
        tmp.text = "Final Time: " + finalFormatted;
    }
}