using System;
using UnityEditor.Advertisements;
using UnityEngine;

[CreateAssetMenu(fileName = "Action", menuName = "PlayerSim/Action")]
public class ActionData : ScriptableObject
{
    public string displayName;
    public float actionLength = 10f;
    public Advertisement[] ads;
}

[Serializable]
public class Advertisement
{
    public NeedType need;
    public float gain;
}