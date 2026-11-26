using UnityEngine;

[CreateAssetMenu(fileName = "Need", menuName = "PlayerSim/NeedType")]
public class NeedType : ScriptableObject
{
    public float startValue = 60f;
    public float DecayAmount = .15f;
    public UrgencyCurve urgencyCurve = UrgencyCurve.Linear;

    public float Urgency(float value)
    {
        //float urgencyValue = Mathf.Clamp01(value/100f); --> this made the player take the worst obj due to, when the value is larger --> means a higher score (opposite of what we want)
        //float urgencyValue = Mathf.Clamp01(100f/value);
        float urgencyValue = (100f/value);

        switch (urgencyCurve)
        {
            case UrgencyCurve.Linear:
                return urgencyValue;
            case UrgencyCurve.Quadratic:
                return urgencyValue * urgencyValue;
            default:
                return urgencyValue;
        }
    }
}

public enum UrgencyCurve
{
    Linear,
    Quadratic
}