using UnityEngine;
using System.Collections.Generic;

public class BossSpawnTrigger : MonoBehaviour
{
    [SerializeField] LayerMask enterObjectLayers;
    [SerializeField] AudioSource startSong;
    [SerializeField] AudioSource stopSong;
    [SerializeField] List<GameObject> activateObjects;
    [SerializeField] List<GameObject> deactivateObjects;
    [SerializeField] bool triggerOnce = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {



    }

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & enterObjectLayers.value) != 0)
        {
            Debug.Log("hit collider");
            if (stopSong)
            {
                stopSong.Stop();
            }
            if (startSong)
            {
                startSong.Play();
            }
            foreach (GameObject ob in activateObjects)
            {
                ob.SetActive(true);
            }
            foreach (GameObject ob in deactivateObjects)
            {
                ob.SetActive(true);
            }
            if (triggerOnce)
            {
                Destroy(gameObject);
            }
        } else
        {
            Debug.Log("no hit");
        }      
    }
    
}
