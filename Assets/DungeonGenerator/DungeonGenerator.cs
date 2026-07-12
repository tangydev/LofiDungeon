using System;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    [SerializeField]
    private bool DebugMode = false;

    [SerializeField]
    private GameObject wall, floor;
    
    [SerializeField]
    private int width = 10;
    [SerializeField]
    private int height = 10;
    
    private Node[,] dungeon;

    public void Start()
    {
        dungeon = GenerateDungeon();
        if (!DebugMode)
        {
            CreateMesh(dungeon);
        }
    }

    private void CreateMesh(Node[,] dungeon)
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var node = dungeon[x, y];
                GameObject prefabToInstantiate = null;
                int height = 0;

                switch (node.type)
                {
                    case Node.NodeType.Wall:
                        prefabToInstantiate = wall;
                        height = 1;
                        break;
                    case Node.NodeType.Floor:
                        prefabToInstantiate = floor;
                        height = 0;
                        break;
                }

                if (prefabToInstantiate != null)
                {
                    var instance = Instantiate(prefabToInstantiate, new Vector3(x, height, y), Quaternion.identity);
                    instance.transform.parent = transform;
                }
            }
        }
    }

    private Node[,] GenerateDungeon()
    {
        var dungeon = new Node[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                {
                    dungeon[x, y] = gameObject.AddComponent<Node>();
                    dungeon[x, y].type = Node.NodeType.Wall;
                }
                else
                {
                    dungeon[x, y] = gameObject.AddComponent<Node>();
                    dungeon[x, y].type = Node.NodeType.Floor;
                }
            }
        }
        return dungeon; 
    }

    public void OnDrawGizmos()
    {
        if (!DebugMode)
            return;

        if (dungeon != null && dungeon.Length > 0)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var node = dungeon[x, y];

                    switch (node.type)
                    {
                        case Node.NodeType.Wall:
                            Gizmos.color = Color.black;
                            break;
                        case Node.NodeType.Floor:
                            Gizmos.color = Color.gray;
                            break;
                        case Node.NodeType.Empty:
                            Gizmos.color = Color.white;
                            break;
                    }
                    Gizmos.DrawCube(new Vector3(x, 0, y), Vector3.one);
                }
            }
        }   
    }
}

public class Node : MonoBehaviour
{
    public int x;
    public int y;
    public NodeType type;
    public enum NodeType
    {
        Empty,
        Wall,
        Floor
    }
}