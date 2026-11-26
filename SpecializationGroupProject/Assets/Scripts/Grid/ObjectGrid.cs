using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using Unity.AI.Navigation;
using UnityEditorInternal;
using UnityEngine;

public class ObjectGrid : MonoBehaviour
{
    public struct Tile
    {
        public bool isOccupied; // might not need
        public Vector3 pos;
        public Vector3 Scale;
        public GameObject sprite;
        public Tile(bool a, Vector3 b, Vector3 c)
        {
            isOccupied = a;
            pos = b;
            Scale = c;

            GameObject tileSprite = Resources.Load<GameObject>("VisualTile");
            sprite = Instantiate(tileSprite, pos + Vector3.up * .1f, tileSprite.transform.rotation);
            sprite.transform.localScale = new Vector3(Scale.x, Scale.z, 1) * 3;

        }
    }

    private Tile[,] grid;
    private HashSet<Vector3> OccupiedTiles = new();
    private NavMeshSurface surface;
    public int tilesPerRow = 10;
    public int tileSize = 5;
    public float Offset = 1;
    [SerializeField]
    private GameObject ObjToPlace;
    
    [SerializeField]
    private Transform gridStartPos;

    private const float yPosStart = 0.5f;

    private void Awake()
    {
        grid = new Tile[tilesPerRow, tilesPerRow];
    }

    private void OnEnable()
    {
        // display grid
    }
    private void OnDisable()
    {
        // hide grid
    }
    void Start()
    {
        surface = GetComponent<NavMeshSurface>();
        CreateGrid();
        UpdateOccupiedTiles();
    }

    void Update()
    {
        Debug.Log("update");
        UpdateGhostObjPos();
    }

    private void UpdateGhostObjPos()
    {
        if(ObjToPlace == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 hitPos = hit.point;
            Vector3 SnappedPos = GetSnappedPos(hitPos);
            Debug.Log("snapped pos: " + SnappedPos);
            ObjToPlace.GetComponent<MeshRenderer>().material.color = OccupiedTiles.Contains(SnappedPos) ? Color.red : Color.green; //expensive??
            ObjToPlace.transform.position = SnappedPos;
        }
    }

    private void UpdateOccupiedTiles()
    {
        OccupiedTiles.Clear();
        List<SmartObject> objects = FindObjectsByType<SmartObject>().ToList();

        foreach (SmartObject obj in objects)
        {
            Vector3 newPos = GetSnappedPos(obj.transform.position);
            
            obj.transform.position = new Vector3(newPos.x, yPosStart * obj.transform.localScale.y, newPos.z);
            OccupiedTiles.Add(GetSnappedPos(newPos));
        }
        RebuildNavMesh();
    }

    private Vector3 GetSnappedPos(Vector3 aPos)
    {
        return new Vector3(Mathf.Round(aPos.x/tileSize) * tileSize, Mathf.Round(aPos.y / tileSize) * tileSize, Mathf.Round(aPos.z / tileSize) * tileSize);
    }

    private void CreateGrid()
    {
        for(int x = 0; x < grid.GetLength(0); x++)
        {
            for (int z = 0; z < grid.GetLength(1); z++)
            {
                
                Tile newTile = new Tile(false, GetSnappedPos( GetTilePos(x,z) + gridStartPos.position + Vector3.one), GetTileScale());
                grid[x,z] = newTile;
            }

        }
    }

    public void RebuildNavMesh()
    {
        surface.BuildNavMesh();
    }

    private Vector3 GetTilePos(int x, int z)
    {
        Vector3 pos = new Vector3(x, 0, z) * tileSize * Offset;
        return pos;
    }
    private Vector3 GetTileScale()
    {
        Vector3 scale = new Vector3(tileSize, .1f, tileSize);
        return scale;
    }
    //private void OnDrawGizmos()
    //{
    //    if (grid == null) return;
        
    //    for (int x = 0; x < grid.GetLength(0); x++)
    //    {
    //        for (int z = 0; z < grid.GetLength(1); z++)
    //        {
    //            Tile currentTile = grid[x,z];
    //            Gizmos.color = currentTile.isOccupied ? Color.red : Color.green;
    //            Gizmos.DrawWireCube(currentTile.pos + Vector3.one * 1, currentTile.Scale);
    //        }
    //    }
    //}
}
