using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class TypewriterScript : MonoBehaviour
{
    [SerializeField] float timePerChar = 0.05f;
    [SerializeField] string typeText;
    [SerializeField] bool typeOnStart = false;
    [SerializeField] TextMeshProUGUI text;
    Coroutine typing;
    void Start()
    {
        if (text == null)
            text = GetComponentInChildren<TextMeshProUGUI>();
        if (typeOnStart)
            StartTyping(typeText);
    }
    public void StartTyping(string fullText)
    {
        if (typing != null)
        {
            StopCoroutine(typing);
        }

        typing = StartCoroutine(TypeText(fullText));
    }

    public void StartTypingTemporary(string fullText)
    {
        if (typing != null)
        {
            Debug.Log("Stopping previous typing");
            StopCoroutine(typing);
        }

        typing = StartCoroutine(TypeTextTemporary(fullText));
    }

    IEnumerator TypeText(string fullText)
    {
        //Debug.Log(text != null);
        text.text = fullText;
        text.ForceMeshUpdate();
        int totalCharacters = text.textInfo.characterCount;
        int counter = 0;
        Debug.Log(fullText);

        while (counter <= totalCharacters)
        {
            text.maxVisibleCharacters = counter;
            counter++;
            //Debug.Log("typewritering");
            yield return new WaitForSeconds(timePerChar);
        }

        typing = null;

    }

    IEnumerator TypeTextTemporary(string fullText)
    {
        text.text = fullText;
        text.ForceMeshUpdate();
        int totalCharacters = text.textInfo.characterCount;
        int counter = 0;
        Debug.Log(fullText);

        while (counter <= totalCharacters)
        {
            text.maxVisibleCharacters = counter;
            counter++;
            //Debug.Log("typewritering");
            yield return new WaitForSeconds(timePerChar);
        }

        yield return new WaitForSeconds(2f);
        //Debug.Log("disabling explain box");
        UIManager.instance.CloseDialogue();
        typing = null;
    }
}
