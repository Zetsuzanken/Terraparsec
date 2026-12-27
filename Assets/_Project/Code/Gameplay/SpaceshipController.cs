using UnityEngine;
using UnityEngine.InputSystem;

public class SpaceshipController : MonoBehaviour
{
    public float thrustForce = 6.76f;
    public float maxSpeed = 8f;
    public float deceleration = 20f;

    // Matches the old Input Manager "Horizontal" axis settings.
    private const float InputResponse = 3f;
    private const float StickDeadZone = 0.19f;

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
        ReadInput();
        HandleRotation();
    }

    private void ReadInput()
    {
        // Start the ramp from zero again after any pause or warp.
        if (GameState.IsBlocked)
        {
            input = 0f;
            return;
        }

        float target = 0f;
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                target += 1f;
            }

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                target -= 1f;
            }
        }

        float stick = Gamepad.current != null ? Gamepad.current.leftStick.x.ReadValue() : 0f;
        if (target == 0f && Mathf.Abs(stick) > StickDeadZone)
        {
            input = stick;
            return;
        }

        // Reversing direction starts from zero instead of ramping through it.
        if (target * input < 0f)
        {
            input = 0f;
        }

        input = Mathf.MoveTowards(input, target, InputResponse * Time.unscaledDeltaTime);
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
