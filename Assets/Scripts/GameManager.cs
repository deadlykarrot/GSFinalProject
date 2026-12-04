using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject pillarBoss;
    [SerializeField] GameObject player;
    [SerializeField] Animator canvasAnimator;

    public bool win = false;
    
    public static GameManager instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
            instance = this;
        //DontDestroyOnLoad(gameObject);
    }

    //// Update is called once per frame
    //void Update()
    //{

    //}

    public void CheckForBoss()
    {
        Debug.Log("Checking for boss");
        if (pillarBoss != null && pillarBoss.activeInHierarchy)
        {
            win = false;
            LoadLose();
        }
        else if (pillarBoss == null)
        {
            win = true;
            LoadLose();
        }
        return;
    }

    public void LoadLose()
    {
        StartCoroutine(LoadEndScene());
    }

    IEnumerator LoadEndScene()
    {
        canvasAnimator.SetBool("Fade", true);
        yield return new WaitForSeconds(1f);
        GetComponent<SceneChanger>().LoadNextSceneInBGByName("EndScene");
        yield return null;
    }
}
