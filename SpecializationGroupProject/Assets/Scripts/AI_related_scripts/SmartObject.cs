using System.Collections.Generic;
using UnityEngine;

public class SmartObject : MonoBehaviour
{

    public ActionData[] actions;
    public Transform InteractionPoint;
    private HashSet<Vector3> edgePositions;
    private void Start()
    {
        //SetInteractionPointPos();

    }

    private void GetEdgeVertex()
    {

    }

    //private void SetInteractionPointPos()
    //{
    //    Vector3 newPos = new Vector3(transform.position.x, 0, transform.localScale.z + transform.position.z);
    //    InteractionPoint.position = newPos;
    //}



}
