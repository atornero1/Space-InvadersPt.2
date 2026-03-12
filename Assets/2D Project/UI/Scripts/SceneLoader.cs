using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

  public void LoadGame()
  {     
        StartCoroutine(_LoadGame());

        IEnumerator _LoadGame()
        {
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync("Intro");
            while (!loadOperation!.isDone) yield return null;

            // wait until scene is loaded and ready then find player
            GameObject playerObj = GameObject.Find("Player");
            Debug.Log(playerObj.name);
        }
    }

   public void LoadCredits()
    {
        StartCoroutine(_LoadCredits());

        IEnumerator _LoadCredits()
        {
            yield return new WaitForSecondsRealtime(2f);
            Time.timeScale = 1f;
            
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync("Credits2");
            while (!loadOperation.isDone) yield return null;
            
            Debug.Log("Credits Loaded");
            ReturnToMenuAfterDelay(); 
        }
    }

    public void ReturnToMenuAfterDelay()
    {
        StartCoroutine(WaitAndLoadMenu());
    }

    IEnumerator WaitAndLoadMenu()
    {
        yield return new WaitForSecondsRealtime(15f);
        SceneManager.LoadScene("Main Meny");
    }
}