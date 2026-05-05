using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    private Vector3 offset = new Vector3(0f, 2f, -10f);
    public float smoothTime = 0.25f;
    private Vector3 cameraVelocity = Vector3.zero;

    [SerializeField]
    private Transform player;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        Vector3 playerPosition = player.position + offset;

        transform.position = Vector3.SmoothDamp(transform.position, playerPosition, ref cameraVelocity, smoothTime);


    }
}
