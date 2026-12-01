using UnityEngine;
using TMPro;
public class GoldDisplayCode : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI GoldText;
    [SerializeField] Inventory Inventory;
    void Start()
    {
        GoldText.text = Inventory.Gold + "Gold";
    }

    public void UpdateGoldAmount()
    {
        GoldText.text = Inventory.Gold + "Gold";
    }
}
