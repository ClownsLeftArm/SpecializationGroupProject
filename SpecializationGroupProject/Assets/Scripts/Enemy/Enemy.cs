using UnityEngine;
using System;

public class Enemy : MonoBehaviour
{

    [Header("Enemy Stats")]
    public string enemyName;
    [SerializeField]
    private float damage;
    [SerializeField]
    private float strength;
    [SerializeField]
    private float defence;
    [SerializeField]
    private float maxHealth;

    [Header("Enemy Drops")]
    [SerializeField]
    int gold;

    private float currentHealth;
    private float armour;

    public float Damage => damage;
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public int GetGold => gold;

    public void SetHealth()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        
    }

    public bool TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0) return true;
        else return false;
    }
}
