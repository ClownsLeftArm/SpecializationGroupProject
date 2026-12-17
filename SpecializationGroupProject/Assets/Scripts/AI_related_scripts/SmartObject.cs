using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

public class SmartObject : MonoBehaviour
{

    public ActionData[] actions;
    public Transform InteractionPoint;
    public GameObject Body;
    public GameObject Arrow;
    public Material furnitureMaterial;
    public bool isPlaced = false;
    private void Start()
    {

        transform.localScale = transform.localScale * 0.99f; //to avoid the object being e.g exactly 4 and occuping tiles its not overlapping
    }

    public HashSet<Vector3> GetEdgeVertex(SmartObject obj)
    {
        HashSet<Vector3> edgePositions = new();
        Vector3 start = obj.transform.position;
        float yRotation = math.abs((int)obj.transform.eulerAngles.y);
        float localScaleX = obj.Body.transform.localScale.x;
        float localScaleZ = obj.Body.transform.localScale.z;

        if (yRotation == 90 || yRotation == 270)
        {
            // flip
            localScaleX = obj.Body.transform.localScale.z;
            localScaleZ = obj.Body.transform.localScale.x;
        }
        
        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                if (math.abs(i) == math.abs(j)) continue;
                Vector3 newEdge = new Vector3(start.x + localScaleX / 2 * i, start.y, start.z + localScaleZ / 2 * j);
                edgePositions.Add(newEdge);
            }
        }

        return edgePositions;
    }

    public void OnPlacement()
    {
        if (Arrow && isPlaced)
        {
            DestroyImmediate(Arrow);
        }
        
    }

    private void OnDrawGizmos()
    {
       

        List<Vector3> edges = GetEdgeVertex(this).ToList();
        foreach (Vector3 v in edges)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(v, .25f);

        }
        Gizmos.DrawSphere(InteractionPoint.position, .5f);
    }

}
