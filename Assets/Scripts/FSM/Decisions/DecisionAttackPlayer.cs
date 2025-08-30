using Unity.VisualScripting;
using UnityEngine;

public class DecisionAttackPlayer : FSMDecision
{
    public float fovAngle = 90;
    public Transform fovPoint;
    public float attackRange = 10f;
    private EnemyBrain enemy;

    private void Awake()
    {
        enemy = GetComponent<EnemyBrain>();

    }
    public override bool Decide()
    {
        return AttackPlayer();
    }

    private bool AttackPlayer()
    {
        if(enemy.Player == null) return false;
        Vector2 directionToPlayer = (enemy.Player.position - fovPoint.position);
        float angleToPlayer = Vector3.Angle(directionToPlayer, fovPoint.up);

        RaycastHit2D hit = Physics2D.Raycast(fovPoint.position, directionToPlayer, attackRange);

        if (angleToPlayer < fovAngle / 2)
        {
            if(hit.collider == null) return false;
            if (hit.collider.CompareTag("Player"))
            {
                // WE SPOTTED THE PLAYER!
                print("SEEN!");
                Debug.DrawRay(fovPoint.position, directionToPlayer, Color.red);
                
                return true;
            }
            
        }

        return false;
    }

   

}

