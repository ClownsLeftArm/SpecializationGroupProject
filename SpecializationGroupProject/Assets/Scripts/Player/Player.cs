using UnityEngine;
using System;

public class Player : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField]
    private float damage;
    [SerializeField]
    private float maxHealth;

    private float currentHealth;

    public float Damage => damage;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public bool TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0) return true;
        else return false;
    }
}
