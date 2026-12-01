using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class DialogueGroup : MonoBehaviour
{
    //This is a list of all your dialogue
    [SerializeField] List<DialogueLine> lines = new List<DialogueLine>();
    int lineIndex = 0;

    //runs through each dialogue in list until there's none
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
