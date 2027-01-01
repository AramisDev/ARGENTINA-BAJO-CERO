using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class PlayerMovement : MonoBehaviour
{
    
    public float Speed;
    public float JumpForce;
    private float h, v;

    private bool isGrounded;
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        rb = GetComponent<Rigidbody>();

    }

    // Update is called once per frame
   
    void Update()
    {
        h = 0f;
        v = 0f;
       
        if (Keyboard.current == null) return;
        if (Keyboard.current.dKey.isPressed)     h += 1f;
        if (Keyboard.current.aKey.isPressed)     h -= 1f;
        if (Keyboard.current.wKey.isPressed)     v += 1f;
        if (Keyboard.current.sKey.isPressed)     v -= 1f;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded == true)
        {
            rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
        }

        Ray ray = new Ray(transform.position, Vector3.down);
        Debug.DrawRay(ray.origin, ray.direction * 3.5f, Color.lightBlue);

        if (Physics.Raycast(ray, 3.5f))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }

    }
    void FixedUpdate()
    {
        Vector3 dir = (transform.forward * v + transform.right * h).normalized;
        rb.linearVelocity = new Vector3(dir.x * Speed, rb.linearVelocity.y, dir.z * Speed);
    }

}
