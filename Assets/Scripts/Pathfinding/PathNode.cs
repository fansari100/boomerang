using UnityEngine;
public class PathNode
{
    public int f {get => g + h;}
    public int g {get; set;}
    public int h {get; set;}
    public bool IsValid {get; set;}
    public PathNode Previous {get; set;}
    public (int x, int y) Index {get; private set;}
    public float Size {get; private set;}
    public Vector3 Position {get; private set;}

    public PathNode(int x, int y, bool isValid, float size)
    {
        Index = (x, y);
        IsValid = isValid;
        Size = size;
        Position = new Vector3(x * Size + Size / 2, y * Size + Size / 2, 0f);
    }
}
