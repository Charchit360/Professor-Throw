using Unity.VisualScripting;
using UnityEngine;

public class ActionChase : FSMAction
{
    [SerializeField] private float chaseSpeed;
    private EnemyBrain enemy;
    [SerializeField] private float rotateSpeed;
    private void Awake()
    {
        enemy = GetComponent<EnemyBrain>();
    }
    public override void Act()
    {
        ChasePlayer();
    }

    private void ChasePlayer()
    {
        if (enemy.Player == null) return;

        if (Vector3.Distance(transform.position, enemy.Player.position) >= 1.5f)
        {
            transform.position = Vector3.MoveTowards(transform.position, enemy.Player.position, chaseSpeed * Time.deltaTime);
        }

       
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

}