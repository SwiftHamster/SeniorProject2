using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    //public Animator anim;
    //private Rigidbody2D rb;

    [SerializeField]
    private float speed;
    public float dashSpd = 1.05f;

    public Rigidbody2D myRigidBody;

    bool isGrounded;
    int jumpCount;
    private float gravity = 9.81f;
    public float jumpForce = 50f;
    public int moveSpd = 5;

    // Start is called before the first frame update
    void Start()
    {

        //isFacingRight = true;
        //rb = GetComponent<Rigidbody2D>();
        //anim = GetComponent<Animator>();D

    }

    //private bool isFacingRight;
    
    
    // Update is called once per frame
    void Update()
    {

        //anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        //anim.SetFloat("Altitude", rb.velocity.y);

        /*if (Input.GetKey(KeyCode.E))
        {
            anim.SetBool("attackTrue", true);
        }
        else
        {
            anim.SetBool("attackTrue", false);
        }*/

        if (isGrounded)
        {
            jumpCount = 0;
        }

        if (!isGrounded && myRigidBody.velocity.y == 0)
        {
            myRigidBody.velocity = Vector2.down * gravity;
        }

        /*if (Input.GetKey(KeyCode.S) == true)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                myRigidBody.velocity = Vector2.down * speed * dashSpd;

            }
            else
                myRigidBody.velocity = Vector2.down * speed;
        }*/


        if (Input.GetKey(KeyCode.D) && isGrounded)
        {
            
            if (Input.GetKey(KeyCode.LeftShift))
            {
                //myRigidBody.velocity = Vector2.right * speed * dashSpd;
                myRigidBody.AddForce(Vector2.right * moveSpd * dashSpd);

            }
            else
                //myRigidBody.velocity = Vector2.right * speed;
                myRigidBody.AddForce(Vector2.right * moveSpd);
           
        }
        /*else if (Input.GetKey(KeyCode.D) && !isGrounded)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                myRigidBody.velocity = Vector2.right * (speed / 2) * dashSpd;
            }
            else
                myRigidBody.velocity = Vector2.right * (speed / 2);
        }*/

        if (Input.GetKey(KeyCode.A) && isGrounded)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                //myRigidBody.velocity = Vector2.left * speed * dashSpd;
                myRigidBody.AddForce(Vector2.left * moveSpd * dashSpd);

            }
            else
                //myRigidBody.velocity = Vector2.left * speed;
                myRigidBody.AddForce(Vector2.left * moveSpd);
        }
        /*else if (Input.GetKey(KeyCode.A) && !isGrounded)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                myRigidBody.velocity = Vector2.left * (speed / 2) * dashSpd;
            }
            else
                myRigidBody.velocity = Vector2.left * (speed / 2);
        }*/

        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < 1)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                //myRigidBody.velocity += Vector2.up * speed * dashSpd;
                myRigidBody.AddForce(Vector2.up * jumpForce * dashSpd, ForceMode2D.Impulse);
                jumpCount++;
            }
            else
            {
                //myRigidBody.velocity += Vector2.up * speed * 2;
                myRigidBody.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                jumpCount++;
                Debug.Log("Yessir");

            }

            //Jump Does Not Work, Look More into AddForce

        }

        /*if(isFacingRight && rb.velocity.x < 0)
        {
            Flip();
        }
        else if (!isFacingRight && rb.velocity.x > 0)
        {
            Flip();
        }*/


    }

/*    public void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;

    }*/

    /*private bool isGrounded()
    {
        return Physics2D.BoxCast(coll.bounds.center, new Vector2(coll.bound.center, )
    }*/

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("MvblObj1"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("MvblObj1"))
        {
            isGrounded = false;
        }
    }

    
}


