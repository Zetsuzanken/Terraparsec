using UnityEngine;

public class SpaceshipController : MonoBehaviour
{
    public float thrustForce = 6.76f;
    public float maxSpeed = 8f;
    public float deceleration = 20f;

    private Rigidbody2D rb;
    private float input;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.linearDamping = 0;
        rb.angularDamping = 0;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void Update()
    {
        input = Input.GetAxis("Horizontal");
        HandleRotation();
    }

    private void FixedUpdate()
    {
        if (input != 0)
        {
            rb.AddForce(new Vector2(input * thrustForce, 0), ForceMode2D.Force);
        }

        float velocityX = Mathf.Clamp(rb.linearVelocity.x, -maxSpeed, maxSpeed);

        if (Mathf.Abs(input) < 0.1f)
        {
            velocityX = Mathf.MoveTowards(velocityX, 0, deceleration * Time.fixedDeltaTime);
        }

        rb.linearVelocity = new Vector2(velocityX, rb.linearVelocity.y);
    }

    private void HandleRotation()
    {
        if (rb.linearVelocity.x > 0.1f)
        {
            transform.rotation = Quaternion.Euler(0, 0, -90);
        }
        else if (rb.linearVelocity.x < -0.1f)
        {
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }
    }

    public void Teleport(Vector3 position)
    {
        transform.position = position;
        rb.position = position;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        input = 0f;
        rb.Sleep();
    }
}
