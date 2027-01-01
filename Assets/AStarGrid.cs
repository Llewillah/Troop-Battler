using System.Collections.Generic;
using UnityEngine;

public class AStarGrid
{
    GridNode[,] nodes;
    List<GridNode> openList;
    List<GridNode> closedList;

    int horiMove = 10, diagMove = 14;

    Vector2Int[] directions = new Vector2Int[]
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right,
        new Vector2Int(-1, 1), // Up-Left
        new Vector2Int(1, 1), // Up-Right
        new Vector2Int(-1, -1), // Down-Left
        new Vector2Int(1, -1) // Down-Right
    };
    public AStarGrid(int xNodes, int yNodes)
    {
        nodes = new GridNode[xNodes, yNodes];
        openList = new List<GridNode>();
        closedList = new List<GridNode>();

        for(int i = 0; i < xNodes; i++)
        {
            for(int j = 0; j < yNodes; j++)
            {
                nodes[i, j] = new GridNode(i, j);
            }
        }
    }

    List<GridNode> FindPath(GridNode startNode, GridNode targetNode) 
    {
        openList.Clear();
        closedList.Clear();

        openList.Add(startNode);

        startNode.gCost = 0;

        while (openList.Count > 0)
        {
            GridNode node = openList[0];
            //Get the node with the lowest fCost from the open list
            foreach (GridNode n in openList)
            {
                if(n.fCost < node.fCost)
                {
                    node = n;
                }
            }

            openList.Remove(node);
            closedList.Add(node);

            if (node == targetNode)
            {
                break;
            }

            // Check neighbours 
            foreach (Vector2Int dir in directions)
            {
                
                if (!nodes[node.x + dir.x, node.y + dir.y].traversable || closedList.Contains(nodes[node.x + dir.x, node.y + dir.y]))
                {
                    continue;
                }

                GridNode nextNode = nodes[node.x + dir.x, node.y + dir.y];

                int newGCost = node.gCost + (dir.x == 0 || dir.y == 0 ? horiMove : diagMove);
                //caluculate dist from target
                int dx = Mathf.Abs(nextNode.x - targetNode.x);
                int dy = Mathf.Abs(nextNode.y - targetNode.y);
                int newHCost = Mathf.Min(dx, dy) * diagMove + Mathf.Abs(dx - dy) * horiMove;
                int newFCost = newGCost + newHCost;

                //update next node if it hasnt been checked yet or if a new path has been found
                if(newFCost < nextNode.fCost || !openList.Contains(nextNode))
                {
                    nextNode.gCost = newGCost;
                    nextNode.hCost = newHCost;
                    nextNode.fCost = newFCost;
                    nextNode.parent = node;

                    if(!openList.Contains(nextNode))
                    {
                        openList.Add(nextNode);
                    }
                }
            }
        }

        // Go back through path
        List<GridNode> path = new List<GridNode>();
        GridNode currentNode = targetNode;
        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }
        path.Reverse();

        return path;
    }
}
