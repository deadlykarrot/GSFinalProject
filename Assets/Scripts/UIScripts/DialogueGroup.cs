using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class DialogueGroup : MonoBehaviour
{
    [SerializeField] List<DialogueLine> lines = new List<DialogueLine>();

    int lineIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
        
    //}

    // Update is called once per frame
    //void Update()
    //{
        
    //}

    public void NextDialogue()
    {
        if (lineIndex < lines.Count)
        {
            lines[lineIndex].RunEvents();
            UIManager.instance.OpenDialogue(lines[lineIndex].text);
            lineIndex++;
        }
        else
        {
            UIManager.instance.CloseDialogue();
        }
    }
}
