using TMPro;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEditor;
using UnityEngine.UI;

public class StoreItem : MonoBehaviour
{
    [SerializeField] Item ItemToBuy;
    [SerializeField] TextMeshProUGUI ItemName;
    [SerializeField] Image ItemImage;
    [SerializeField] TextMeshProUGUI ItemStatsText;

    private string StatText;

    private void Start()
    {
        StatText = "Physical: " + ItemToBuy.Physical + "\n" + "Magical: " + ItemToBuy.Magic + "\n" + "Defence: " + ItemToBuy.Defence;


        ItemImage.sprite = ItemToBuy.itemSprite;
        ItemName.text = ItemToBuy.name;
        ItemStatsText.text = StatText;
    }

}
