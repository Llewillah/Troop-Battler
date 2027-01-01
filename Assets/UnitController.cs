using System.Collections.Generic;
using UnityEngine;

public class UnitController : MonoBehaviour
{
    public float soldierSize, soldierSpacing;

    public List<Unit> unitList { get; set; }
    public void SelectUnit() { }

    public void DeselectUnit() { }

    void GetTargetPos(Vector2 targetPos, float angle, int length)
    {
        int TESTINTDELETETHIS = 0;
        float magnitude = soldierSpacing + soldierSize;
        int row = 0;
        float radAngle = Mathf.Deg2Rad * angle;
        Vector2 increase = new Vector2(magnitude * Mathf.Cos(radAngle), magnitude * Mathf.Sin(radAngle));
        Vector2 startPos = -((increase / 2) * (length - 1));
        Vector2 curStep = startPos;
        Vector2 yIncrease = new Vector2(increase.y, -increase.x);

        foreach (Unit u in unitList)
        {
            if (curStep == -startPos + increase + yIncrease * row)
            {
                row++;
                curStep = startPos + yIncrease * row;

                if ((unitList.Count - (length * row)) / length < 1)
                {
                    curStep = -((increase / 2) * (unitList.Count - (length * row) - 1)) + yIncrease * row;
                }
            }

            Vector2 target = new Vector2(curStep.x + targetPos.x, curStep.y + targetPos.y);

            if (TESTINTDELETETHIS == 0) 
            {
                u.SetLeader(true);
                TESTINTDELETETHIS++;
            }

            u.SetTarget(curStep + targetPos, angle + 90);
            curStep += increase;
        }
    }

    public void SetTarget(Vector2 mouseStart, Vector2 mouseEnd) 
    {
        Vector2 mid = (mouseEnd + mouseStart) / 2;
        float a = Mathf.Atan2(mid.y - mouseStart.y, mid.x - mouseStart.x) * Mathf.Rad2Deg;

        float distance = Mathf.Sqrt((mouseEnd.x - mouseStart.x) * (mouseEnd.x - mouseStart.x) + (mouseEnd.y - mouseStart.y) * (mouseEnd.y - mouseStart.y));

        Debug.DrawLine(mouseStart, mouseEnd, Color.red, 10);
        GetTargetPos(mid, a, Mathf.RoundToInt(distance / (soldierSize + soldierSpacing)));
    }

    void ResetUnit() 
    {
        foreach (Unit u in unitList)
        {
            u.SetLeader(false);
        }
    }
}
