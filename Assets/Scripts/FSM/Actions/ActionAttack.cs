using UnityEngine;

public class ActionAttack : FSMAction
{
    [SerializeField] private float rotateSpeed;
    private EnemyBrain enemy;
    [SerializeField] private GameObject enemyProjectile;
    private Rigidbody2D enemyProjectileRB;
    [SerializeField] private float throwForce = 15f;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private AudioClip shootAudio;
    private AudioSource audioSource;

    private void Awake()
    {
        enemy = GetComponent<EnemyBrain>();
        enemyProjectileRB = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }
    public override void Act()
    {
        if(enemy.Player == null) return;    
        RotateTowardsTarget();
        Attack();   


    }

    private void RotateTowardsTarget()
    {

        Vector3 targetPosition = enemy.Player.position;
        Vector3 direction = (targetPosition - transform.position);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle - 90f);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );


    }

    private void Attack()
    {
        audioSource.PlayOneShot(shootAudio, 1f); // Play the shooting sound effect
        Debug.Log("Attacking Player!");
        // Instantiate the projectile and assign it to a local variable
        GameObject projInstance = Instantiate(enemyProjectile, shootPoint.position, transform.rotation);
        Debug.Log("Instantiated Projectile");

        // Set collider to non-trigger on instantiated projectile
        Collider2D projectileCollider = projInstance.GetComponent<Collider2D>();
        if (projectileCollider != null)
        {
            projectileCollider.isTrigger = false;
        }

        // Calculate direction towards player
        Vector2 direction = ((Vector2)enemy.Player.position - (Vector2)shootPoint.position).normalized;

        // Get the Rigidbody2D of the instantiated projectile
        Rigidbody2D projRB = projInstance.GetComponent<Rigidbody2D>();
        if (projRB != null)
        {
            // Apply force to the projectile Rigidbody2D
            projRB.AddForce(direction * throwForce, ForceMode2D.Impulse);
        }
    }

}
