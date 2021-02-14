using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class GridDebugger : MonoBehaviour
{
    // Start is called before the first frame update
    //Grid grid = new Grid(10, 10, 1 / 4f);
    [SerializeField] GameObject start;
    [SerializeField] GameObject target;

    void Start() {
        List<Vector3> path = PathFinder.FindPath(start.transform.position, target.transform.position);
        for (int i = 0; i < path.Count - 1; i++)
        {
            //Debug.Log(path[i]);
            Debug.DrawLine(path[i], path[i + 1], Color.white, 100f);
        }
    }

    /*
    private void DrawGrid()
    {
        for (int x = 0; x < grid.Width; x++) {
            for (int y = 0; y < grid.Height; y++) {
                Debug.DrawLine(new Vector3(x, y) * grid.Size, new Vector3(x, y + 1) * grid.Size, Color.white, 100f);
                Debug.DrawLine(new Vector3(x, y) * grid.Size, new Vector3(x + 1, y) * grid.Size, Color.white, 100f);
                //Handles.Label(new Vector3(x + 0.5f, y + 0.5f) * grid.Size, grid[x, y] + "");
            }
        }
        Debug.DrawLine(new Vector3(0, grid.Height) * grid.Size, new Vector3(grid.Width, grid.Height) * grid.Size, Color.white, 100f);
        Debug.DrawLine(new Vector3(grid.Width, 0) * grid.Size, new Vector3(grid.Width, grid.Height) * grid.Size, Color.white, 100f);
    }
    */
}