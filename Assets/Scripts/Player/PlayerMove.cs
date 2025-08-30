using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f; // Speed of the player movement
    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    private Vector2 movementDirection; // Stores the movement input
    private PlayerMovement playerMovement; // Reference to the PlayerMovement(Input Action) script
    private void Awake()
    {
        // Get the Rigidbody2D component attached to this GameObject
        rb = GetComponent<Rigidbody2D>();
        playerMovement = new PlayerMovement(); // Initialize the PlayerMovement script
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ReadMovement();
        PointMouse(); // Call the method to point the player towards the mouse position
    }
    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void ReadMovement()
    {
        movementDirection = playerMovement.Movement.Move.ReadValue<Vector2>();

    }
    private void MovePlayer()
    {
        rb.MovePosition(rb.position + movementDirection.normalized * speed * Time.fixedDeltaTime); 
    }
    private void PointMouse()
    {
        Vector3 mouseScreenPosition = Input.mousePosition; // Get the mouse position in screen space

        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition); // Convert to world space
        mouseWorldPosition.z = 0; // Set z to 0 for 2D

        Vector2 direction = (mouseWorldPosition - transform.position).normalized; // Calculate the direction to the mouse position
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; // Calculate the angle in degrees
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle)); // Rotate the player to face the mouse position
    }

    private void OnEnable()
    {
        playerMovement.Enable();
    }
    private void OnDisable()
    {
        playerMovement.Disable();
    }
}
