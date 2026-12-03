using UnityEngine;
using System;

public class EnterDungeon : MonoBehaviour
{
    public static event Action EnteredDungeon;

    public void EnterDungeonButton()
    {
        EnteredDungeon?.Invoke();
    }
}
