using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseHandler : MonoBehaviour
{
    InputAction rightClick, leftClick;
    Vector2 startPos;
    List<UnitController> selectedUnits = new List<UnitController>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftClick = InputSystem.actions.FindAction("Attack");
        rightClick = InputSystem.actions.FindAction("Attack1");

        leftClick.performed += ctx => LeftMouseDown();
        leftClick.canceled += ctx => LeftMouseUp();
        rightClick.performed += ctx => RightMouseDown();
        rightClick.canceled += ctx => RightMouseUp();
    }

    void LeftMouseDown() { startPos = GetMousePos(); }
    void LeftMouseUp()
    {
        Collider2D[] selectUnits = Physics2D.OverlapAreaAll(startPos, GetMousePos());

        foreach (UnitController u in selectedUnits)
        {
            u.DeselectUnit();
        }

        selectedUnits.Clear();

        foreach (Collider2D col in selectUnits)
        {
            UnitController controller = col.GetComponent<Unit>().mainUnit;
            if (!selectedUnits.Contains(controller))
            {
                selectedUnits.Add(controller);
                controller.SelectUnit();
            }
        }
    }
    void RightMouseDown()
    {
        startPos = GetMousePos();
    }
    void RightMouseUp()
    {
        Vector2 endPos = GetMousePos();

        //calculates the spacing between multiple selected units
        float distance = Mathf.Sqrt((endPos.x - startPos.x) * (endPos.x - startPos.x) + (endPos.y - startPos.y) * (endPos.y - startPos.y));
        float a = Mathf.Atan2(endPos.y - startPos.y, endPos.x - startPos.x) * Mathf.Rad2Deg;
        float radAngle = Mathf.Deg2Rad * a;
        float magnitude = distance / selectedUnits.Count;
        Vector2 increase = new Vector2(magnitude * Mathf.Cos(radAngle), magnitude * Mathf.Sin(radAngle));

        for (int i = 0; i < selectedUnits.Count; i++)
        {
            Debug.Log("tell unit");
            selectedUnits[i].SetTarget(startPos + increase * i, startPos + increase * (i + 1));
        }
    }

    Vector2 GetMousePos()
    {
        return Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    }
}
