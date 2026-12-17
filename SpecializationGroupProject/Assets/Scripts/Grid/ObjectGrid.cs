using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Unity.AI.Navigation;
using Unity.Mathematics;
using UnityEngine;
using Debug = UnityEngine.Debug;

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
            sprite = Instantiate(tileSprite, pos + Vector3.up * .1f, tileSprite.transform.rotation, d);
            sprite.transform.localScale = new Vector3(Scale.x, Scale.z, 1)  * 3.3333333f;

        }
    }

    public enum GridState
    {
        idle,
        placing,
        removing
    }

    [SerializeField]
    private Transform tileContainer;
    [SerializeField]
    private GameObject RemovalWarningUI;

    
    private Transform InteractionPoint;
    private MeshRenderer objRenderer = null;
    private Tile[,] grid;
    private HashSet<Vector3> TilesOnGround = new();
    private HashSet<Vector3> OccupiedTiles = new();
    private NavMeshSurface surface;
    private bool GridIsActive = true;
    private bool isOdd;
    private bool canPlace = false;
    private PlayerSim playerSim;
    public GridState gridState;
    public GameObject toggleButton;
    [SerializeField] private GameObject cancelText;



    //public int tilesXrow, tilesZrow;
    [SerializeField]
    public SmartObject ObjToPlace;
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
        playerSim = FindAnyObjectByType<PlayerSim>();
        CreateGrid();
        UpdateOccupiedTiles();
        SwitchState(GridState.idle);
        
        //turn of grid on start
        //Toggle();

        //hide grid
        //tileContainer.gameObject.SetActive(false);

    }

    void Update()
    {
        //if (!GridIsActive) return;
        if (gridState == GridState.idle) return;

        PlayerInput();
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
            objRenderer = ObjToPlace.Body.GetComponent<MeshRenderer>();
            InteractionPoint = ObjToPlace.InteractionPoint;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 hitPos = hit.point;
            Vector3 SnappedPos = GetSnappedPos(hitPos);
            Vector3 SnappedInteractionPos = GetSnappedPos(ObjToPlace.InteractionPoint.position);

            canPlace = CheckCanPlace(SnappedPos, SnappedInteractionPos);

            //to be placed at the mousePos
            ObjToPlace.transform.position = SnappedPos;

            //to be placed on the floor correctly
            ObjToPlace.transform.position = GetPlacementPos(ObjToPlace);
        }

        objRenderer.material.color = canPlace ? Color.green : Color.red;
    }

    private bool CheckCanPlace(Vector3 SnappedPos, Vector3 SnappedInteractionPos)
    {

        if (!TilesOnGround.Contains(SnappedPos) || OccupiedTiles.Contains(SnappedPos))
        {
            return false;
        }
        if (!TilesOnGround.Contains(SnappedInteractionPos) || OccupiedTiles.Contains(SnappedInteractionPos))
        {
            return false;
        }

        // loop all the verticies to check if it overlapps with a occupied tile or is out of bounds
        List<Vector3> vertices = ObjToPlace.Body.GetComponent<MeshFilter>().mesh.vertices.ToList();
        foreach (Vector3 v in vertices)
        {
            Vector3 vertexWorldPos = ObjToPlace.transform.TransformPoint(v);
            Vector3 snapped = GetSnappedPos(vertexWorldPos);

            if (OccupiedTiles.Contains(snapped) || !TilesOnGround.Contains(snapped))
            {
                return false;
            }
            
        }

        // loop edges
        List<Vector3> edges = new();
        edges.AddRange(ObjToPlace.GetEdgeVertex(ObjToPlace));
        foreach (Vector3 e in edges)
        {
            Vector3 snapped = GetSnappedPos(e);
            if (OccupiedTiles.Contains(snapped) || !TilesOnGround.Contains(snapped))
            {
                return false;
            }
            
        }

        return true;
    }

    private void PlayerInput()
    {
        switch (gridState)
        {
            case GridState.placing:
                UpdateGhostObjPos();
                PlacingInput();
                break;
            case GridState.removing:
                RemovingInput();
                break;
        }
    }

    private void PlacingInput()
    {
        if (!ObjToPlace) return;

        //placement input from the player
        if (Input.GetMouseButtonDown(1))
        {
            PlaceObj();
            return;
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            SwitchState(GridState.idle);
        }
        
        //rotate input
        if (Input.GetKeyDown(KeyCode.Q))
        {
            ObjToPlace.transform.eulerAngles += new Vector3(0, -90, 0);
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            ObjToPlace.transform.eulerAngles += new Vector3(0, 90, 0);
        }
    }
    private void RemovingInput()
    {
        //placement input from the player
        if (Input.GetMouseButtonDown(1))
        {
            RemoveObj();
            return;
        }        
        if (Input.GetKeyDown(KeyCode.F))
        {
            SwitchState(GridState.idle);
            return;
        }

    }

    private void PlaceObj()
    {
        if (!canPlace || !ObjToPlace) return;
        ObjToPlace.isPlaced = true;
        objRenderer.material = ObjToPlace.furnitureMaterial;
        //ObjToPlace.transform.position = GetSnappedPos(ObjToPlace.transform.position);
        ObjToPlace.transform.position = GetPlacementPos(ObjToPlace);
        ObjToPlace = null;
        UpdateOccupiedTiles();
        playerSim.GetSmartObjects();
    }

    private void RemoveObj()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            GameObject hitObj;
            SmartObject smartObj = hit.collider.gameObject.GetComponentInParent<SmartObject>();

            if (!smartObj)
            {
                return;
            }
            
            hitObj = smartObj.gameObject;

            if (!hitObj) 
            {
                Debug.Log("didn't hit an object");
                return;
            }
            
            Debug.Log("We hit an object");
            
            if (smartObj)
            {
                Debug.Log("What we hit was a smartobject");
                if (!PlayerHaveEnoughSmartObjs(smartObj))
                {
                    Debug.LogError("Can't remove because the sim needs to have a way to gain the needs back");
                    return;
                }
                DestroyImmediate(hitObj);
                playerSim.GetSmartObjects();
                UpdateOccupiedTiles();
            }
            
        }
    }

    private bool PlayerHaveEnoughSmartObjs(SmartObject objToRemove)
    {
        List<NeedType> offeredNeeds = new();
        foreach (ActionData action in objToRemove.actions)
        {
            foreach (Advertisement ad in action.ads)
            {
                offeredNeeds.Add(ad.need);
            }
        }

        Dictionary<NeedType, int> numberOfObjPerNeed = new();
        foreach (NeedType n in playerSim.needTypes)
        {
            numberOfObjPerNeed.Add(n, 0);
        }


        List<SmartObject> smartObjs = playerSim.smartObjects;
        foreach(SmartObject obj in smartObjs)
        {
            if (!obj.isPlaced) continue;
            foreach(ActionData action in obj.actions)
            {
                foreach(Advertisement ad in action.ads)
                {
                    numberOfObjPerNeed[ad.need]++;
                }
            }
        }

        foreach (NeedType n in offeredNeeds)
        {
            if (numberOfObjPerNeed[n] <= 1)
            {
                return false;
            }
        }

        return true;
    }

    private void UpdateOccupiedTiles()
    {
        OccupiedTiles.Clear();
        List<SmartObject> objects = FindObjectsByType<SmartObject>().ToList();

        foreach (SmartObject obj in objects)
        {
            Vector3 newPos = GetPlacementPos(obj);

            obj.transform.position = newPos;
            OccupiedTiles.Add(GetSnappedPos(newPos));

            Vector3 SnappedInteractionPos = GetSnappedPos(obj.InteractionPoint.position);
            OccupiedTiles.Add(SnappedInteractionPos);

            List<Vector3> vertices = obj.Body.GetComponent<MeshFilter>().mesh.vertices.ToList();
            foreach (Vector3 v in vertices)
            {
                Vector3 vertexWorldPos = obj.Body.transform.TransformPoint(v);
                Vector3 snapped = GetSnappedPos(vertexWorldPos);
                OccupiedTiles.Add(snapped);
            }

            // loop edges
            List<Vector3> edges = new();
            edges.AddRange(obj.GetEdgeVertex(obj));
            foreach(Vector3 e in edges)
            {
                Vector3 snapped = GetSnappedPos(e);
                //Debug.Log("original: " + e);
                //Debug.Log("snapped: " + snapped);
                OccupiedTiles.Add(snapped);
            }
            
            obj.OnPlacement();

        }
        RebuildNavMesh();
    }

    private Vector3 GetPlacementPos(SmartObject obj)
    {
        Vector3 CurrentPos = obj.transform.position;

        Vector3 newPos = GetSnappedPos(CurrentPos);
        newPos = new Vector3(newPos.x, yPosStart * obj.Body.transform.localScale.y, newPos.z);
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
                    Tile newTile = new Tile(false, TilePos/* + transform.position*//* + gridStartPos.position*/ /*+ Vector3.one*/, GetTileScale(), tileContainer);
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
                    Tile newTile = new Tile(false, TilePos/* + transform.position*//* + gridStartPos.position*/ /*+ Vector3.one*/, GetTileScale(), tileContainer);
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

    public void SwitchState(GridState state)
    {
        switch (state)
        {
            case GridState.placing:
                gridState = GridState.placing;
                if (ObjToPlace != null)
                {
                    ObjToPlace.gameObject.SetActive(true);
                }
                toggleButton.SetActive(true);
                cancelText.SetActive(true);
                break;
            case GridState.removing:
                gridState = GridState.removing;
                if (ObjToPlace != null)
                {
                    ObjToPlace.gameObject.SetActive(false);
                }
                toggleButton.SetActive(true);
                cancelText.SetActive(true);
                break;
            case GridState.idle:
                gridState = GridState.idle;
                if (ObjToPlace != null)
                {
                    ObjToPlace.gameObject.SetActive(false);
                }
                toggleButton.SetActive(false);
                cancelText.SetActive(false);
                break;
        }
    }

    public void PlacementToggle()
    {
        if (gridState == GridState.placing)
        {
            SwitchState(GridState.removing);
            toggleButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Swap to Placing";
            return;
        }
        if (gridState == GridState.removing)
        {
            SwitchState(GridState.placing);
            toggleButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Swap to Removing";
            return;
        }
    }

    public void SelectObj(GameObject obj)
    {
        GameObject newObj = Instantiate(obj, new Vector3(0, 0, 0), quaternion.identity); 
        ObjToPlace = newObj.GetComponent<SmartObject>();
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

        foreach (Vector3 v in TilesOnGround)
        {
            Gizmos.color = OccupiedTiles.Contains(v) ? Color.red : Color.green;
            Gizmos.DrawWireCube(v, new Vector3(1, 1, 1));
        }
    }
}
