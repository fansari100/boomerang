using System.Collections.Generic;
using UnityEngine;

public class PathFinder
{
    public static PathGrid Nodes;

    public static List<Vector3> FindPath(Vector3 start, Vector3 target)
    {
        Nodes.Reset();
        PathNode startNode = Nodes[start];
        PathNode targetNode = Nodes[target];
        HashSet<PathNode> open = new HashSet<PathNode>{startNode};
        HashSet<PathNode> closed = new HashSet<PathNode>();

        startNode.g = 0;
        startNode.h = GetDistance(startNode, targetNode);

        while (open.Count > 0)
        {
            PathNode current = GetLowestCostNode(open);
            if (current == targetNode)
            {
                return TracePath(targetNode);
            }
            closed.Add(current);

            foreach (PathNode neighbor in Nodes.GetNeighbors(current))
            {
                if (!closed.Contains(neighbor))
                {
                    if (neighbor.IsValid)
                    {
                        int g = GetDistance(current, neighbor);
                        if (g < neighbor.g)
                        {
                            neighbor.Previous = current;
                            neighbor.g = g;
                            neighbor.h = GetDistance(neighbor, targetNode);

                            if (!open.Contains(neighbor))
                            {
                                open.Add(neighbor);
                            }
                        }
                    }
                    else
                    {
                        closed.Add(neighbor);
                    }
                }
            }
        }

        return null;
    }

    private static List<Vector3> TracePath(PathNode node)
    {
        List<Vector3> path = new List<Vector3>();
        path.Add(node.Position);
        PathNode current = node;
        while (current.Previous != null)
        {
            path.Add(current.Previous.Position);
            current = current.Previous;
        }
        path.Reverse();
        return path;
    }

    private static PathNode GetLowestCostNode(HashSet<PathNode> open)
    {
        PathNode lowest = null;
        int f = int.MaxValue;
        foreach (PathNode node in open)
        {
            if (lowest == null)
            {
                lowest = node;
            }
            else if (node.f < f)
            {
                lowest = node;
                f = lowest.f;
            }
        }
        open.Remove(lowest);
        return lowest;
        /*
        int index = 0;
        for (int i = 1; i < open.Count; i++)
        {
            if (open[i].f < open[index].f)
            {
                index = i;
            }
        }
        PathNode node = open[index];
        open.RemoveAt(index);
        return node;
        */
    }

    private static int GetDistance(PathNode node, PathNode target)
    {
        int dx = Mathf.Abs(node.Index.x - target.Index.x);
        int dy = Mathf.Abs(node.Index.y - target.Index.y);
        return 10 * (dx + dy) -6 * Mathf.Min(dx, dy);
    }
}
