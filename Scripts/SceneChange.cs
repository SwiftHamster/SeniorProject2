using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{

    public string SceneName;
    // public Animator fadeAnimator;
    //public float fadeTime = 0.5f;
    public Vector2 newPlayerPos;
    private Transform player;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        player = collision.transform; 
        //fadeAnimator.Play("FadeToBlack");
        SceneManager.LoadScene(SceneName);
        
    }

    IEnumerator DelayFade()
    {
        yield return new WaitForSeconds(1);
        //SceneManager.LoadScene(SceneName);
        player.position = newPlayerPos;
    }

}
