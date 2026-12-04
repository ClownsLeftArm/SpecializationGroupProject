using UnityEngine;
using TMPro;
public class GoldDisplayCode : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI GoldText;
    void Start()
    {
        GoldText.text ="Gold: " + Inventory.gold;
    }

    public void UpdateGoldAmount()
    {
        GoldText.text ="Gold: " + Inventory.gold;
    }
}
