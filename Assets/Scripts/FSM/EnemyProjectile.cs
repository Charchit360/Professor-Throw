using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    //private GameOverManager gameOverManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 5f); // Destroy the projectile after 5 seconds to prevent memory leaks
        //gameOverManager = GetComponent<GameOverManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           //gameOverManager.GameOver();

            Debug.Log("Projectile hit the player!");
            // Here you can add logic to damage the player or destroy the projectile
            Destroy(gameObject); // Destroy the projectile on hit
            Destroy(collision.gameObject); // Destroy the player or handle player damage
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            Debug.Log("Projectile hit a wall!");
            // Here you can add logic for what happens when the projectile hits a wall
            Destroy(gameObject); // Destroy the projectile on hit
        }
    }
}
