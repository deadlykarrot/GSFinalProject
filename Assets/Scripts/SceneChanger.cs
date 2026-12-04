using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
        
    //}

    //// Update is called once per frame
    //void Update()
    //{
        
    //}

    public void LoadNextSceneInBG()
    {
        StartCoroutine(LoadNextSceneBG());
    }

    public void LoadNextSceneInBGByName(string name)
    {
        StartCoroutine(LoadNextSceneBGName(name));
    }

    public void LoadNextSceneInBGByIndex(int index)
    {
        StartCoroutine(LoadNextSceneBGName(index));
    }

    IEnumerator LoadNextSceneBG()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }

    IEnumerator LoadNextSceneBGName(string name)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(name);
        Time.timeScale = 1f;
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }

    IEnumerator LoadNextSceneBGName(int index)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(index);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}
