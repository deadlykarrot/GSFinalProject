using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndScreenManager : MonoBehaviour
{
    [SerializeField] Button replayButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        replayButton.onClick.AddListener(ClickReplay);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ClickReplay()
    {
        SceneManager.LoadScene("NEWTutorialLevel");
    }
}
