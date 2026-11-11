using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MovingObject : MonoBehaviour
{
    [SerializeField] List<Transform> positions = new List<Transform>();

    int positionIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
        
    //}

    //// Update is called once per frame
    //void Update()
    //{
        
    //}

    public void MoveToNextPostion()
    {
        if (positionIndex < positions.Count)
        {
            transform.position = positions[positionIndex].position;
        }
    }

}
