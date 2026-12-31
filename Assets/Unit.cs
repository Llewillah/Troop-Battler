using UnityEngine;

public class Unit : MonoBehaviour
{
    Agent unitAgent;
    public UnitController mainUnit { get; set; }

    private void Start()
    {
        unitAgent = GetComponent<Agent>();
    }

    public void SetTarget(Vector2 target, float angle) 
    {
        unitAgent.SetFinalTarget(target);
    }
}
