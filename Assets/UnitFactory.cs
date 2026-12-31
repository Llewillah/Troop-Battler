using System.Collections.Generic;
using UnityEngine;

public class UnitFactory : MonoBehaviour
{
    public GameObject unitPrefab;

    private void Start()
    {
        GameObject obj = new GameObject();

        obj.AddComponent<UnitController>();
        UnitController uC = obj.GetComponent<UnitController>();

        uC.soldierSize = .25f;
        uC.soldierSpacing = .25f;

        List<Unit> units = new List<Unit>();

        for (int i = 0; i < 50; i++)
        {
            GameObject unit = Instantiate(unitPrefab);
            unit.transform.parent = obj.transform;
            unit.GetComponent<Unit>().mainUnit = uC;
            units.Add(unit.GetComponent<Unit>());
        }

        uC.unitList = units;
    }
}
