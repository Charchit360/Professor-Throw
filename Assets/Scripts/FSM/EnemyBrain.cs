using UnityEngine;

public class EnemyBrain : MonoBehaviour
{
    [SerializeField] private string initState;
    [SerializeField] private FSMState[] states;
    public FSMState currentState { get; set; }

    public Transform Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChangeState(initState); 
    }

    // Update is called once per frame
    void Update()
    {
        if (currentState == null)
        {
            return;
        }
        currentState.UpdateState(this); 

    }
    public void ChangeState(string id)
    {
        FSMState newState = GetState(id);
        if (newState == null)
        {
            return;
        }
        currentState = newState;

    }

    private FSMState GetState(string id)
    {
        foreach (var state in states)
        {
            if (state.ID == id)
            {
                return state;
            }
        }
        
        return null;
    }
}
