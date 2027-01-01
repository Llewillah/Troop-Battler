using UnityEngine;

public class GridNode 
{
    public GridNode parent;
    public int x;
    public int y;
    public bool traversable = true;
    public int fCost;
    public int gCost;
    public int hCost;

    public GridNode(int x, int y) 
    {
        this.x = x;
        this.y = y;
    }
}

