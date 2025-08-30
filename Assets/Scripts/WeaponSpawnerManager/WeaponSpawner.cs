using System.Collections;
using UnityEngine;

public class WeaponSpawner : MonoBehaviour
{
    [SerializeField] private GameObject weaponPrefab; // Prefab of the weapon to spawn
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnWeapon()); // Start the coroutine to spawn weapons
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator SpawnWeapon()
    {
        while (true)
        {
            Vector2 spawnPosition = GetRandomPosition();
            Instantiate(weaponPrefab, spawnPosition, Quaternion.identity);
            yield return new WaitForSeconds(5f); // Wait for 5 seconds before spawning the next weapon
        }
    }

    private Vector2 GetRandomPosition()
    {
        // Generate a random position within the bounds of the screen
        float x = Random.Range(-7.5f, 7.5f); // Adjust these values based on your game area
        float y = Random.Range(-3.5f, 3.5f); // Adjust these values based on your game area
        return new Vector2(x, y);
    }
}
