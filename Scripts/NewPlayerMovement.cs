using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class NewPlayerMovement : MonoBehaviour
{
    public Rigidbody2D myBody;
    public float moveSpeed;
    public float jumpSpeed;
    public float drag;
    public bool grounded;
    public BoxCollider2D groundCheckBox;
    public LayerMask groundMask;
    private int jumpCount;
    public Animator animator;

    void Start()
    {
        
    }

    
    void Update()
    {
        float xInput = Input.GetAxis("Horizontal");
        float yInput = Input.GetAxis("Vertical");

        animator.SetFloat("Speed", Mathf.Abs(xInput * moveSpeed));
        animator.SetFloat("Jump", yInput * jumpSpeed);
        //Vector2 direction = new Vector2(xInput, yInput).normalized;
        //myBody.velocity = direction * speed;

        if (grounded)
        {
            jumpCount = 0;
        }

        if (Mathf.Abs(xInput) > 0)
        {
            myBody.velocity = new Vector2(xInput*moveSpeed, myBody.velocity.y);

            float direction = Mathf.Sign(xInput);
            transform.localScale = new Vector3(direction, 1, 1);
        }

        if (Mathf.Abs(yInput) > 0 && grounded && jumpCount < 1)
        {
            //myBody.velocity = new Vector2(myBody.velocity.x, yInput*jumpSpeed);
            myBody.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);
            jumpCount++;
        }


    }


    private void FixedUpdate()
    {
        checkGround();

        if (grounded && Input.GetAxis("Horizontal") == 0 && myBody.velocity.y <= 0)
        { 
            myBody.velocity *= drag; 
        }

    }

    /*void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("MvblObj1"))
        {
            grounded = true;
        }
    }*/

    void checkGround()
    {
        grounded = Physics2D.OverlapAreaAll(groundCheckBox.bounds.min, groundCheckBox.bounds.max, groundMask).Length > 0;
    }
}
