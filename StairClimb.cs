using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StairClimb : MonoBehaviour
{
    public float climbSpeed = 3f;
    private Rigidbody2D rb;
    private bool isClimbing = false;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isClimbing)
        {
            float verticalInput = Input.GetKey(KeyCode.W) ? 1f :
                                  Input.GetKey(KeyCode.S) ? -1f : 0f;

            rb.velocity = new Vector2(0, verticalInput * climbSpeed);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Stair"))
        {
            isClimbing = true;
            rb.gravityScale = 0f;
            rb.velocity = Vector2.zero;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Stair"))
        {
            isClimbing = false;
            rb.gravityScale = 1f;
        }
    }
}
