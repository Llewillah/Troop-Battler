using UnityEngine;
using System.Collections.Generic;

public class Agent : MonoBehaviour
{
    Stack<Vector2> path;
    Vector2 curtarget, finalTarget;

    bool leader = false;

    private void Update()
    {
        if (leader)
        {
            if ((Vector2)transform.position != curtarget)
            {
                transform.position = Vector2.MoveTowards(transform.position, curtarget, 5 * Time.deltaTime);
            }
            else
            {
                if (path.Count > 0)
                {
                    curtarget = path.Pop();
                    Debug.Log("New Target: " + curtarget);
                }
                else
                {
                    leader = false;
                }
            }
        }
    }
    public void SetFinalTarget(Vector2 finalTarget) 
    {
        this.finalTarget = finalTarget;

        if ((finalTarget - (Vector2)transform.position).magnitude < 1) 
        {
            
        }

        if (leader) 
        { 
            path = AStarGrid.instance.GetPath(transform.position, finalTarget);
            curtarget = path.Pop();
        }
    }

    public void SetLeader(bool isLeader) 
    {
        leader = isLeader;
    }
}
