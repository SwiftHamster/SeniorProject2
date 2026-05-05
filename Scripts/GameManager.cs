using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;

    public GameObject[] persistentObj;

    private void Awake()
    {
        if (Instance != null)
        {
            CleanNDestroy();
            return;
        }
        else 
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            MarkPersistentObjs();
        }

    }

    private void MarkPersistentObjs()
    {
        foreach(GameObject obj in persistentObj)
        {
            if (obj != null)
            {
                DontDestroyOnLoad(obj);
            }
        }
    }

    private void CleanNDestroy()
    {
        foreach(GameObject obj in persistentObj)
        {
            Destroy(obj);
        }

        Destroy(gameObject);

    }

}
