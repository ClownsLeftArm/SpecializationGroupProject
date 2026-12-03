using UnityEngine;
using TMPro;
public class GoldDisplayCode : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI GoldText;
    void Start()
    {
        GoldText.text ="Gold: " + Inventory.Gold;
    }

    public void UpdateGoldAmount()
    {
        GoldText.text ="Gold: " + Inventory.Gold;
    }
}
