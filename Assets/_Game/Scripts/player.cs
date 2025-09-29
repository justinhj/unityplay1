using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
public class player : MonoBehaviour
{
    public float logInterval = 1.0f;
    private Transform playerTransform;// Start is called once before the first execution of Update after the MonoBehaviour is created
      // Adjustable speed value visible in the Inspector
    public float moveSpeed = 5f;

    // A reference to the Rigidbody2D component (essential for physics movement)
    private Rigidbody2D rb;
    private PlayerControls controls; 
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Instantiate the generated controls class
        controls = new PlayerControls();

        // 2. Subscribe to the 'performed' event of the Move action
        controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        
        // 3. Subscribe to the 'canceled' event to stop movement when keys are released
        controls.Player.Move.canceled += ctx => moveInput = Vector2.zero;
    }

    void OnEnable()
    {
        // Enable the action map when the script starts
        controls.Player.Enable();
    }

    void OnDisable()
    {
        // Disable the action map when the script is disabled or destroyed
        controls.Player.Disable();
    }

    void FixedUpdate()
    {
        // Use the stored moveInput (from the Input System) for physics movement
        // We only care about the X axis for left/right movement
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }
    void Start()
    {
        playerTransform = transform;
        StartCoroutine(LogPositionRoutine());

         rb = GetComponent<Rigidbody2D>();
        
        // Ensure the Rigidbody2D is not null
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D component not found on the player!");
        }
    }

    // Update is called once per frame
    void Update()
    {
  
    }
    
    /// <summary>
    /// Coroutine that waits for 'logInterval' seconds, logs the position, and repeats.
    /// </summary>
    IEnumerator LogPositionRoutine()
    {
        // This 'while' loop runs forever once the Coroutine is started.
        while (true)
        {
            // 1. Log the current position of the player
            Debug.Log($"Player Position: {playerTransform.position}");

            // 2. Wait for the specified interval (1 second by default)
            yield return new WaitForSeconds(logInterval);
        }
    }
}
