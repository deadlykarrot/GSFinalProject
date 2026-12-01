using UnityEngine;
using UnityEngine.Events;
[System.Serializable]
public class DialogueLine
{
    //events you want to happen with dialogue like: movement, audio, etc.
    public UnityEvent happenWithLine;
    public string text;
    public void RunEvents()
    {
        happenWithLine?.Invoke();
    }
}
