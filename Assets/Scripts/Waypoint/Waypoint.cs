using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField] private Vector3[] points;
    public Vector3 EntityPosition { get; set; }

    public Vector3[] Points => points;

    private bool isgameStarted;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isgameStarted = true;
        EntityPosition = transform.position;
    }

    public Vector3 GetPosition(int pointIndex)
    {
        return EntityPosition + points[pointIndex];
    }
    private void OnDrawGizmos()
    {
        if(isgameStarted==false && transform.hasChanged)
        {
            EntityPosition = transform.position;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
