using System;
using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;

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
            sprite.transform.localScale = new Vector3(Scale.x, Scale.z, 1)  * 3.3333333f;

            //sprite.transform.localScale = new Vector3(Scale.x, Scale.z, 1) * 3;
        }
    }
    [SerializeField]
    private SmartObject ObjToPlace;
    private Transform InteractionPoint;
    [SerializeField]
    private Transform tileContainer;
    private MeshRenderer objRenderer = null;
    private Tile[,] grid;
    private HashSet<Vector3> TilesOnGround = new();
    private HashSet<Vector3> OccupiedTiles = new();
    private NavMeshSurface surface;
    private bool GridIsActive = true;
    private bool isOdd;
    private bool canPlace = false;



    //public int tilesXrow, tilesZrow;
    public const float yPosStart = 0.5f;
    public int tilesPerRow;
    public float tileSize;

    public float Offset = 1;



    private void Awake()
    {
        //tileSize = transform.localScale.x / tilesPerRow;
        tilesPerRow = (int)(transform.localScale.x / tileSize);
        

        isOdd = tilesPerRow % 2 != 0 ? true : false;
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
        
        //turn of grid on start
        //Toggle();

        //hide grid
        //tileContainer.gameObject.SetActive(false);

    }

    void Update()
    {
        if (!GridIsActive) return;
        UpdateGhostObjPos();
    }

    private void UpdateGhostObjPos()
    {
        if (ObjToPlace == null)             // might not refresh when switching objects..................................................
        {
            objRenderer = null;
            InteractionPoint = null;
            return;
        }

        if (objRenderer == null || InteractionPoint == null)
        {
            objRenderer = ObjToPlace.GetComponent<MeshRenderer>();
            InteractionPoint = ObjToPlace.InteractionPoint;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 hitPos = hit.point;
            Vector3 SnappedPos = GetSnappedPos(hitPos);
            
            if (!TilesOnGround.Contains(SnappedPos) || OccupiedTiles.Contains(SnappedPos))
            {
                objRenderer.material.color = Color.red;
                canPlace = false;
            }
            else
            {
                objRenderer.material.color = Color.green;
                canPlace = true;
            }

            // loop all the verticies to check if it overlapps with a occupied tile or is out of bounds
            List<Vector3> vertices = ObjToPlace.GetComponent<MeshFilter>().mesh.vertices.ToList();

            foreach (Vector3 v in vertices)
            {
                Vector3 vertexWorldPos = ObjToPlace.transform.TransformPoint(v);
                Vector3 snapped = GetSnappedPos(vertexWorldPos);

                if (OccupiedTiles.Contains(snapped) || !TilesOnGround.Contains(snapped))
                {
                    objRenderer.material.color = Color.red;
                    canPlace = false;
                }
            }
            
            //to be placed at the mousePos
            ObjToPlace.transform.position = SnappedPos;

            //to be placed on the floor correctly
            ObjToPlace.transform.position = GetPlacementPos(ObjToPlace.transform, ObjToPlace.transform.position);
        }

        //placement inputn from the player
        if (Input.GetMouseButtonDown(0))
        {
            PlaceObj();
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            ObjToPlace.transform.eulerAngles += new Vector3(0, transform.localEulerAngles.y - 90, 0);
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            ObjToPlace.transform.eulerAngles += new Vector3(0, transform.localEulerAngles.y + 90, 0);
        }
    }

    private void PlaceObj()
    {

        //check so the tile and all the neigbouring tile are not occupied
        // the interaction point on the objToBePlaced need to be in a reaceble spot for the player

        if (!canPlace) return;
        
        //add allt the tiles that the obj is overlapping to the occupied tiles hashmap

        objRenderer.material.color = Color.grey;
        //ObjToPlace.transform.position = GetSnappedPos(ObjToPlace.transform.position);
        ObjToPlace.transform.position = GetPlacementPos(ObjToPlace.transform, ObjToPlace.transform.position);
        ObjToPlace = null;
        UpdateOccupiedTiles();
        PlayerSim.GetSmartObjects();
    }

    private void UpdateOccupiedTiles()
    {
        OccupiedTiles.Clear();
        List<SmartObject> objects = FindObjectsByType<SmartObject>().ToList();

        foreach (SmartObject obj in objects)
        {
            Vector3 newPos = GetPlacementPos(obj.transform, obj.transform.position);
            obj.transform.position = newPos;
            OccupiedTiles.Add(GetSnappedPos(newPos));

            List<Vector3> vertices = obj.GetComponent<MeshFilter>().mesh.vertices.ToList();

            foreach (Vector3 v in vertices)
            {
                Vector3 vertexWorldPos = obj.transform.TransformPoint(v);
                Vector3 snapped = GetSnappedPos(vertexWorldPos);
                OccupiedTiles.Add(snapped);
            }

            //original
            //Vector3 newPos = GetSnappedPos(obj.transform.position);
            //obj.transform.position = new Vector3(newPos.x, yPosStart * obj.transform.localScale.y, newPos.z);
            //OccupiedTiles.Add(GetSnappedPos(newPos));
        }
        RebuildNavMesh();
    }

    private Vector3 GetPlacementPos(Transform trans, Vector3 pos)
    {
        
        Vector3 newPos;
        newPos = GetSnappedPos(pos);
        newPos = new Vector3(newPos.x, yPosStart * trans.localScale.y, newPos.z);
        return newPos;
    }

    private Vector3 GetSnappedPos(Vector3 aPos)
    {
        if (isOdd)
        {
            return new Vector3(Mathf.Round(aPos.x/tileSize) * tileSize, 0, Mathf.Round(aPos.z / tileSize) * tileSize);
        }
        else
        {
            return new Vector3(Mathf.Floor(aPos.x/tileSize) * tileSize + tileSize/2, 0, Mathf.Floor(aPos.z / tileSize) * tileSize + tileSize/2);
        }
    }

    private void CreateGrid()
    {


        //for (int x = 0; x < grid.GetLength(0); x++)
        //{
        //    for (int z = 0; z < grid.GetLength(1); z++)
        //    {
        //        Tile newTile = new Tile(false, GetSnappedPos(GetTilePos(x, z) + gridStartPos.position + Vector3.one), GetTileScale(), tileContainer);
        //        grid[x, z] = newTile;
        //    }

        //}

        //Debug.Log("is odd = " + isOdd);
        if (isOdd)
        {
            //create from the middle of the ground plane (odd numbers)
            for (int x = -grid.GetLength(0) / 2; x <= grid.GetLength(0) / 2; x++)
            {
                for (int z = -grid.GetLength(1) / 2; z <= grid.GetLength(1) / 2; z++)
                {
                    Vector3 TilePos = GetSnappedPos(GetTilePos(x, z));
                    TilesOnGround.Add(TilePos);
                    Tile newTile = new Tile(false, TilePos /* + gridStartPos.position*/ /*+ Vector3.one*/, GetTileScale(), tileContainer);
                    //Debug.Log($"x: {x + tilesPerRow / 2}, z: {z + tilesPerRow / 2}");
                    grid[x + tilesPerRow / 2, z + tilesPerRow / 2] = newTile;
                }
            }
        }
        else
        {
            //create from the middle of the ground plane (even numbers)
            for (int x = -grid.GetLength(0) / 2; x < grid.GetLength(0) / 2; x++)
            {
                for (int z = -grid.GetLength(1) / 2; z < grid.GetLength(1) / 2; z++)
                {
                    Vector3 TilePos = GetSnappedPos(GetTilePos(x, z));
                    TilesOnGround.Add(TilePos);
                    Tile newTile = new Tile(false, TilePos/* + gridStartPos.position*/ /*+ Vector3.one*/, GetTileScale(), tileContainer);
                    grid[x + tilesPerRow / 2, z + tilesPerRow / 2] = newTile;
                }
            }
        }



    }

    public void RebuildNavMesh()
    {
        surface.BuildNavMesh();
    }

    private Vector3 GetTilePos(int x, int z)
    {
        //Vector3 pos = new Vector3(x, 0, z) * tileSize * Offset;
        Vector3 pos = new Vector3(x, 0, z) * tileSize * Offset;
        return pos;
    }
    private Vector3 GetTileScale()
    {
        Vector3 scale = new Vector3(tileSize, .1f, tileSize);
        
        return scale;
    }

    public void Toggle()
    {
        GridIsActive = !GridIsActive;
        if(ObjToPlace != null) Destroy(ObjToPlace.gameObject);
        //ObjToPlace = null;
        tileContainer.gameObject.SetActive(GridIsActive);
    }

    private void OnDrawGizmos()
    {
        //if (grid == null) return;

        //for (int x = 0; x < grid.GetLength(0); x++)
        //{
        //    for (int z = 0; z < grid.GetLength(1); z++)
        //    {
        //        Tile currentTile = grid[x, z];
        //        Gizmos.color = currentTile.isOccupied ? Color.red : Color.green;
        //        Gizmos.DrawWireCube(currentTile.pos + Vector3.one * 1, currentTile.Scale);
        //    }
        //}

        foreach(Vector3 v in TilesOnGround)
        {
            Gizmos.color = OccupiedTiles.Contains(v) ? Color.red : Color.green;
            Gizmos.DrawWireCube(v, new Vector3(1, 1, 1));
        }
    }
}
