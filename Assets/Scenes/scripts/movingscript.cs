

using UnityEngine;

public class movingscript : MonoBehaviour
{
    public float movementspeed = 5f;
    public float jumpforce = 10f;
    public Transform groundcheck;
    public float groundcheckradius = 0.2f;
    public LayerMask groundlayer;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(
            moveInput * movementspeed,
            rb.linearVelocity.y
        );

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpforce
            );
        }
    }
}