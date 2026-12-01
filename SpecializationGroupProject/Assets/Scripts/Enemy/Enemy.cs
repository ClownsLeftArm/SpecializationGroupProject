using UnityEngine;
using System;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField]
    private float strength;
    [SerializeField]
    private float defence;
    [SerializeField]
    private float maxHealth;

    [Header("Enemy Drops")]
    [SerializeField]
    private float gold;

    private float damage;
    private float currentHealth;
    private float armour;

    public static event Action OnEnemyTurnEnd;

    void OnEnable()
    {
        Player.OnPlayerTurnEnd += BeginTurn;
    }

    void OnDisable()
    {
        Player.OnPlayerTurnEnd -= BeginTurn;
    }

    void Start()
    {
        currentHealth = maxHealth;    
    }

    void Update()
    {
        
    }

    void BeginTurn()
    {
        Debug.Log("The enemy has started their turn!");
        EndTurn();
    }

    void EndTurn() 
    {
        OnEnemyTurnEnd?.Invoke();
        Debug.Log("The enemy has ended their turn!");
    }
}
