using UnityEngine;

public class GameSession : MonoBehaviour
{
    public int gridX, gridY;
    public Vector2 gridStartPos;
    public float gridCellSize;
    AStarGrid grid;

    private void Start()
    {
        grid = new AStarGrid(gridX, gridY, gridStartPos, gridCellSize);
    }
}
