using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalScript : MonoBehaviour
{
    // Start is called before the first frame update

    
    private void OnTriggerStay2D(Collider2D collision)
    {
        int sceneNum = SceneManager.GetActiveScene().buildIndex;

        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneNum + 1);
        }
    }

}
