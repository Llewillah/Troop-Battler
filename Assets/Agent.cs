using UnityEngine;

public class Agent : MonoBehaviour
{
    Vector2 finalTarget;
    bool leader = false;

    public void SetFinalTarget(Vector2 finalTarget) 
    {
        this.finalTarget = finalTarget;

        if ((finalTarget - (Vector2)transform.position).magnitude < 1) 
        {
            
        }

        transform.position = finalTarget;
    }

    public void SetLeader() 
    {
        leader = true;
    }
}
