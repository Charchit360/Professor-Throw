using JetBrains.Annotations;
using UnityEngine;

public class ActionPatrol : FSMAction
{
    private int pointIndex;
    private Waypoint waypoint;
    public float patrolSpeed;
    [SerializeField]private float rotateSpeed;
    




    private void Awake()
    {
        waypoint = GetComponent<Waypoint>();
    }
    public override void Act()
    {
        FollowPath();
    }

    private void FollowPath()
    {
        if (waypoint == null || waypoint.Points.Length == 0)
        {
            return;
        }


        // Rotate toward target

        RotateTowardsTarget();






        // Move towards target
        Vector3 nextPos = waypoint.GetPosition(pointIndex);
        
        transform.position = Vector3.MoveTowards(transform.position, nextPos, patrolSpeed * Time.deltaTime);



            if (Vector3.Distance(transform.position, nextPos) < 0.1f)
            {

                pointIndex++;

                if (pointIndex >= waypoint.Points.Length)
                {
                    pointIndex = 0; // Loop back to the start
                }
                

        }
        
    }

    private void RotateTowardsTarget()
    {
        
        Vector3 targetPosition = waypoint.GetPosition(pointIndex);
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
