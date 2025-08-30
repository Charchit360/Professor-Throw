using Unity.VisualScripting;
using UnityEngine;

public class DecisionDetectPlayer : FSMDecision
{
    public float fovAngle = 120;
    public Transform fovPoint;
    public float detectionRange = 10f;
    private EnemyBrain enemy;
    

    private void Awake()
    {
        enemy = GetComponent<EnemyBrain>();
        
    }
    public override bool Decide()
    {
        return DetectPlayer();
    }

    private bool DetectPlayer()
    {
        
        if(enemy.Player == null)
        {
            return false; // No player assigned, cannot detect
        }
        Vector2 directionToPlayer = (enemy.Player.position - fovPoint.position);
        float angleToPlayer = Vector3.Angle(directionToPlayer, fovPoint.up);

        RaycastHit2D hit = Physics2D.Raycast(fovPoint.position, directionToPlayer, detectionRange);

        if (angleToPlayer < fovAngle / 2)
        {
            if (hit.collider.CompareTag("Player"))
            {
                // WE SPOTTED THE PLAYER!
                print("SEEN!");
                Debug.DrawRay(fovPoint.position, directionToPlayer, Color.red);
                //enemy.Player = hit.collider.transform;
                
                return true;
            }
            else
            {
                
                return false;
            }
        }

        return false;
    }

   

}
