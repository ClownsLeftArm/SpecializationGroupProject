using UnityEngine;

public class GearBaseCode : ScriptableObject
{
    public string GearType;


    public int StrengthStat;
    public int DefensiveStat;
    public int MagicStat;

    public int TotalStatValue;

    private void OnEnable()
    {
        StrengthStat = Random.Range(0, 10);
        DefensiveStat = Random.Range(0, 10);
        MagicStat = Random.Range(0, 10);
       
    }
    

}
