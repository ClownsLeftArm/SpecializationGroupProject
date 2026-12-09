using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class SmartObject : MonoBehaviour
{

    public ActionData[] actions;
    public Transform InteractionPoint;
    public GameObject Body;
    public GameObject Arrow;
    public bool isPlaced = false;
    private void Start()
    {
        //SetInteractionPointPos();

        transform.localScale = transform.localScale * 0.99f; //to avoid the object being e.g exactly 4 and occuping tiles its not overlapping
    }

    public void OnPlacement()
    {
        if (Arrow && isPlaced)
        {
            Destroy(Arrow);
        }
        
    }

    //private void SetInteractionPointPos()
    //{
    //    Vector3 newPos = new Vector3(transform.position.x, 0, transform.localScale.z + transform.position.z);
    //    InteractionPoint.position = newPos;
    //}

    private void OnDrawGizmos()
    {
        Vector3 start = transform.position;
        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                //if (i == 0 && j == 0) continue;
                if (math.abs(i) == math.abs(j)) continue;
                Vector3 newEdge = new Vector3(start.x + Body.transform.localScale.x/2 * i, start.y, start.z + Body.transform.localScale.z/2 * j);
                Gizmos.color = Color.yellow;
                Gizmos.DrawSphere(newEdge, .25f);
            }
        }
        
        Gizmos.DrawSphere(InteractionPoint.position, .5f);
    }

}
