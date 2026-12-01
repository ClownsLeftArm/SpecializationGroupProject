using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using Unity.AI.Navigation;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ObjectGrid : MonoBehaviour
{
    public struct Tile
    {
        public bool isOccupied; // might not need
        public Vector3 pos;
        public Vector3 Scale;
        public GameObject sprite;
        public Tile(bool a, Vector3 b, Vector3 c, Transform d)
        {
            isOccupied = a;
            pos = b;
            Scale = c;

            GameObject tileSprite = Resources.Load<GameObject>("VisualTile");
            //sprite = Instantiate(tileSprite, pos + Vector3.up * .1f, tileSprite.transform.rotation);
            sprite = Instantiate(tileSprite, pos + Vector3.up * .1f, tileSprite.transform.rotation, d);
            sprite.transform.localScale = new Vector3(Scale.x, Scale.z, 1) / 9;

            //sprite.transform.localScale = new Vector3(Scale.x, Scale.z, 1) * 3;
        }
    }

    [SerializeField]
    private GameObject ObjToPlace;
    [SerializeField]
    private Transform gridStartPos;
    [SerializeField]
    private Transform tileContainer;

    private Tile[,] grid;
    private HashSet<Vector3> OccupiedTiles = new();
    private NavMeshSurface surface;
    private const float yPosStart = 0.5f;
    private bool GridIsActive = false;

    public int tilesXrow, tilesYrow;
    public int tileSize = 5;        //tile size 4 breaks the placement for some reason!
    public float Offset = 1;
    
    

    private void Awake()
    {
        grid = new Tile[tilesXrow, tilesYrow];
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

        //hide grid
        //tileContainer.gameObject.SetActive(false);

    }

    void Update()
    {
        UpdateGhostObjPos();
        // rotate ghost obj??

    }

    private void UpdateGhostObjPos()
    {
        if(ObjToPlace == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 hitPos = hit.point;
            Vector3 SnappedPos = GetSnappedPos(hitPos);
            
            ObjToPlace.GetComponent<MeshRenderer>().material.color = OccupiedTiles.Contains(SnappedPos) ? Color.red : Color.green; //expensive??
            //to be place at the mousePos
            ObjToPlace.transform.position = SnappedPos;
            //to be placed on the floor correctly
            ObjToPlace.transform.position = GetPlacementPos(ObjToPlace.transform);
        }
        if (Input.GetMouseButtonDown(0))
        {
            PlaceObj();
        }
    }

    private void PlaceObj()
    {
        //update the smartobj list in the player......

        Debug.Log("palce obj");
        ObjToPlace.GetComponent<MeshRenderer>().material.color = Color.grey;
        //ObjToPlace.transform.position = GetSnappedPos(ObjToPlace.transform.position);
        ObjToPlace.transform.position = GetPlacementPos(ObjToPlace.transform);
        ObjToPlace = null;
        UpdateOccupiedTiles();
    }

    private void UpdateOccupiedTiles()
    {
        OccupiedTiles.Clear();
        List<SmartObject> objects = FindObjectsByType<SmartObject>().ToList();

        foreach (SmartObject obj in objects)
        {
            Vector3 newPos = GetPlacementPos(obj.transform);
            obj.transform.position = newPos;
            OccupiedTiles.Add(GetSnappedPos(newPos));

            //original
            //Vector3 newPos = GetSnappedPos(obj.transform.position);
            //obj.transform.position = new Vector3(newPos.x, yPosStart * obj.transform.localScale.y, newPos.z);
            //OccupiedTiles.Add(GetSnappedPos(newPos));
        }
        RebuildNavMesh();
    }

    private Vector3 GetPlacementPos(Transform trans)
    {
        Vector3 newPos;
        newPos = GetSnappedPos(trans.position);
        newPos = new Vector3(newPos.x, yPosStart * trans.localScale.y, newPos.z);
        return newPos;
    }

    private Vector3 GetSnappedPos(Vector3 aPos)
    {
        return new Vector3(Mathf.Round(aPos.x/tileSize) * tileSize, 0 /*Mathf.Round(aPos.y / tileSize) * tileSize*/, Mathf.Round(aPos.z / tileSize) * tileSize);
    }

    private void CreateGrid()
    {
        //for(int x = 0; x < grid.GetLength(0); x++)
        //{
        //    for (int z = 0; z < grid.GetLength(1); z++)
        //    {
        //        Tile newTile = new Tile(false, GetSnappedPos(GetTilePos(x,z) + gridStartPos.position + Vector3.one), GetTileScale(), tileContainer);
        //        grid[x,z] = newTile;
        //    }

        //}

        for (int x = -grid.GetLength(0) / 2; x < grid.GetLength(0) / 2; x++)
        {
            for (int z = -grid.GetLength(1) / 2; z < grid.GetLength(1) / 2; z++)
            {
                Tile newTile = new Tile(false, GetSnappedPos(GetTilePos(x, z) + gridStartPos.position + Vector3.one), GetTileScale(), tileContainer);
                grid[x, z] = newTile;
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
