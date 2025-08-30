using UnityEngine;

public class PlayerWeaponThrow : MonoBehaviour
{
    private PlayerWeaponPickup playerWeaponPickup;
    private GameObject weapon;
    private Rigidbody2D weaponRigidbody; // Rigidbody of the weapon to be thrown

    private Transform weaponPosition;
    private ShootAudio shootAudio; // Audio component for shooting sound effects

    [SerializeField] private float throwForce = 15f; // Force applied when throwing the weapon
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerWeaponPickup = GetComponent<PlayerWeaponPickup>();
        shootAudio = GetComponent<ShootAudio>(); // Get the ShootAudio component for sound effects
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0)) // Check if the left mouse button is pressed
        {
            if (CheckWeaponPickUp()) // Check if the player has a weapon
            {
                shootAudio.playShoot(); // Play the shooting sound effect
                                        // Detach the weapon from the player
                ThrowWeapon(); // Throw the weapon
            }
        }
    }
    
    private bool CheckWeaponPickUp()
    {
        if(playerWeaponPickup.Weapon!=null)
        {
            weapon = playerWeaponPickup.Weapon; // Get the weapon GameObject from PlayerWeaponPickup
            weaponPosition = playerWeaponPickup.WeaponPosition; // Get the weapon position from PlayerWeaponPickup
            weaponRigidbody = weapon.GetComponent<Rigidbody2D>(); // Get the Rigidbody2D component of the weapon
            return true; // Player has a weapon
        }
        return false; // Player does not have a weapon
    }

    
    private void ThrowWeapon()
    {
        weapon.GetComponent<Collider2D>().isTrigger = false; // Set the weapon collider to non-trigger to allow physics interactions

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0; // Set z to 0 to keep it in 2D space

        

        Vector2 direction = ((Vector2)mouseWorld - (Vector2)weaponPosition.position).normalized; // Calculate the direction to throw the weapon


        
        Vector2 force = direction*throwForce; // Calculate the force to apply

        weaponRigidbody.AddForce(force,ForceMode2D.Impulse); // Apply the force to the weapon
        //weaponRigidbody.AddTorque(100,ForceMode2D.Impulse);  // Rotate when thrown



        weapon = null; // Clear the weapon reference after throwing
        playerWeaponPickup.Weapon = null; // Clear the weapon in PlayerWeaponPickup


    }

}
