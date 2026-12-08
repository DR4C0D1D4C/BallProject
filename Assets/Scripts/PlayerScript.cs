using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject gameOverTextObj;

    [Header("Movimiento")]
    [SerializeField] private float force = 5f;
    [SerializeField] private float jumpForce = 20f;

    private Rigidbody rb;
    private PlayerInput input;
    private InputAction move;
    private Vector2 moveInput;
    private Vector3 forceDirection;
    private bool isGameOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();
        gameOverTextObj.SetActive(false);

        move = input.actions["Move"];

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!isGameOver)
        {
            moveInput = move.ReadValue<Vector2>();

            forceDirection.x = moveInput.x * force;
            forceDirection.z = moveInput.y * force;

            rb.AddForce(forceDirection, ForceMode.Force);
        }
    }


    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && !isGameOver)
        {
            Debug.Log("Jumping");
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    public void Retry(InputAction.CallbackContext context)
    {
        if (context.performed && !isGameOver)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = new Vector3(-1, 1, 0);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "SpeedBoost")
        {
            if (!forceDirection.Equals(Vector3.zero))
            {
                rb.AddForce(forceDirection * 1.3f, ForceMode.Impulse);
            }
            else
            {
                rb.AddForce(rb.linearVelocity.normalized * 3.0f, ForceMode.Impulse);
            }
        }

        if (other.gameObject.tag == "SpeedDebuff")
        {
            rb.linearVelocity /= 2;
        }

        if (other.gameObject.tag == "Finish")
        {
            isGameOver = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            gameOverTextObj.SetActive(true);
            gameOverTextObj.GetComponent<TMP_Text>().text = "Game Over\nYou win";
        }
    }


}
