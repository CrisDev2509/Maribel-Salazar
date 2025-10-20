using UnityEngine;

public class PersonajeController : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool vertical = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        SetupMoverseHorizontal();
        SetupMoverseVertical();
        SetupSalto();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("barril"))
        {
            Debug.Log("Colisiono con barril");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("palmera"))
        {
            Debug.Log("Colisiono con una palmera");
            vertical = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        vertical = false;
    }

    void SetupMoverseHorizontal()
    {
        rb.linearVelocityX = 0;
        if (Input.GetKey(KeyCode.D))
        {
            rb.linearVelocityX = 1;
            sr.flipX = false;
        }
        else if(Input.GetKey(KeyCode.A))
        {
            rb.linearVelocityX = -1;
            sr.flipX = true;
        }
    }

    void SetupMoverseVertical()
    {
        rb.linearVelocityY = 0;
        if (vertical)
        {
            rb.linearVelocityY = 1;
        }
    }

    private void SetupSalto()
    {
        if (!vertical)
        {
            rb.gravityScale = 1;
            rb.linearVelocityY = 0;
            if (Input.GetKey(KeyCode.Space))
            {
                rb.gravityScale = 0;
                rb.linearVelocityY = 1;
            }
        }
    }
}
