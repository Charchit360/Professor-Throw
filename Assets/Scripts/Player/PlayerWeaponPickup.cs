using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class PlayerWeaponPickup : MonoBehaviour
{
    [SerializeField]private GameObject weapon;
    public GameObject Weapon
    {
        get => weapon;
        set => weapon = value;
    }// Property to access the weapon GameObject

    [SerializeField] private Transform WeaponPos;

    public Transform WeaponPosition => WeaponPos; // Property to access the weapon position

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (weapon != null)
        {
            weapon.transform.position = WeaponPos.position; // Keep the weapon position updated to the player's weapon position
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Weapon") && weapon==null)
        {
            weapon = collision.gameObject; // Get the weapon GameObject

        }
    }
}
