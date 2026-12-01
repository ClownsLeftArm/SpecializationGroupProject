using UnityEngine;
using System;

public class Player : MonoBehaviour
{
    public static event Action OnPlayerTurnEnd;

    void OnEnable()
    {
        Enemy.OnEnemyTurnEnd += BeginTurn;
        EnterDungeon.EnteredDungeon += BeginTurn;
    }

    void OnDisable()
    {
        Enemy.OnEnemyTurnEnd -= BeginTurn;
        EnterDungeon.EnteredDungeon -= BeginTurn;
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
    
    void BeginTurn()
    {
        Debug.Log("Player has started their turn!");
        EndTurn();
    }

    void EndTurn()
    {
        Debug.Log("Player has ended their turn!");
        OnPlayerTurnEnd?.Invoke();
    }
}
