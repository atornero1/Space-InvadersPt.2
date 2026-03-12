using UnityEngine;
using UnityEngine.SceneManagement; 
using System.Collections;
using TMPro;
using UnityEngine.InputSystem;

public class IntroScipt : MonoBehaviour
{
    public TextMeshProUGUI hiScoreText; 

    void Start()
    {
        // display the High Score for the Intro Screen
        int savedHi = PlayerPrefs.GetInt("SpaceInvaders_HiScore", 0);
        
        // format for score (ex. 0050)
        if(hiScoreText != null)
        {
            hiScoreText.text = savedHi.ToString("D4");
        }

        // timer to start
        StartCoroutine(WaitToStart());
    }

    void Update()
    {
        // mouse click to start
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            StopAllCoroutines();
            LoadGameScene();
        }
    }

    IEnumerator WaitToStart()
    {
        yield return new WaitForSeconds(3f);
        LoadGameScene();
    }

    void LoadGameScene()
    {
        SceneManager.LoadScene("Schmup");
    }
}