using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    private int collisionCounter;
    private ShootAudio shootAudio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collisionCounter = 0; // Initialize the collision counter
        shootAudio = GetComponent<ShootAudio>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.forward * 100 * Time.deltaTime); // Rotate the projectile continuously
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Projectile hit the enemy!");
            // Here you can add logic to damage the enemy or destroy the projectile
            Destroy(gameObject); // Destroy the projectile on hit
            Destroy(collision.gameObject); // Destroy the enemy or handle enemy damage
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            Debug.Log("Projectile hit a wall!");
            collisionCounter++; // Increment the collision counter
            if (collisionCounter >= 5) // If the projectile has hit 3 walls
            {
                Destroy(gameObject); // Destroy the projectile
                Debug.Log("Projectile destroyed after hitting 3 walls.");
            }
        }
        

    }
}
