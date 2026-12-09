using System;
using UnityEngine;
using UnityEngine.UI;

public class NeedsBar : MonoBehaviour
{
    [SerializeField] Image[] fillSprites;
    private int fillValue;
    private PlayerSim playerRef;

    private void Start()
    {
        playerRef = FindAnyObjectByType<PlayerSim>();
    }

    private void Update()
    {
        UpdateBars();
    }

    private void UpdateBars()
    {
        for (int needs = 0; needs < playerRef.needTypes.Length; needs++)
        {
            fillSprites[needs].fillAmount = playerRef.needs[playerRef.needTypes[needs]] / 100;
        }
    }
}
