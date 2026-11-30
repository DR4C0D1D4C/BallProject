using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float force = 5f;
    [SerializeField] private float jumpForce = 20f;

    private Rigidbody rb;
    private PlayerInput input;
    private InputAction move;
    private Vector2 moveInput;
    private Vector3 forceDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();

        move = input.actions["Move"];

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        moveInput = move.ReadValue<Vector2>();

        forceDirection.x = moveInput.x * force;
        forceDirection.z = moveInput.y * force;

        rb.AddForce(forceDirection, ForceMode.Force);
    }


    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Jumping");
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "SpeedBoost")
        {
            rb.AddForce(forceDirection * 1.5f, ForceMode.Impulse);
        }

        if (other.gameObject.tag == "SpeedDebuff")
        {
            rb.AddForce(forceDirection * 0.1f, ForceMode.Impulse);
        }

        if (other.gameObject.tag == "Finish")
        {
            Debug.Log("Win");
        }
    }


}
