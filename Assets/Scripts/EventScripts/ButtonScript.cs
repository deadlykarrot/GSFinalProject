using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ButtonScript : MonoBehaviour, Interactive
{
    //List of events you want the button to run in sequence
    [SerializeField] UnityEvent buttonInteracts;

    public void OnInteract()
    {
        buttonInteracts?.Invoke();
    }
}
