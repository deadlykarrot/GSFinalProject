using UnityEngine;
using UnityEngine.Events;
[System.Serializable]
public class DialogueLine
{
    public UnityEvent happenWithLine;
    public string text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
        
    //}

    //// Update is called once per frame
    //void Update()
    //{
        
    //}
    public void RunEvents()
    {
        happenWithLine?.Invoke();
    }
}
