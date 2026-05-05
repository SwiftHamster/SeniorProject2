using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public GameObject spawnPoint;
    public GameObject player;


    // Start is called before the first frame update
    void Start()
    {
        SpawnPlayer();
    }


    void SpawnPlayer()
    {
        player.transform.position = spawnPoint.transform.position;
    }
}
