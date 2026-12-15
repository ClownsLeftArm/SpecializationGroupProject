using UnityEngine;
using System;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    [Space]
    public string enemyName;
    [SerializeField]
    private int minPhysicalDamage;
    [SerializeField]
    private int maxPhysicalDamage;
    [SerializeField]
    private int minMagicalDamage;
    [SerializeField]
    private int maxMagicalDamage;
    [SerializeField]
    private float maxHealth;
    [SerializeField]
    private int physicalResistance;
    [SerializeField]
    private int magicalResistance;

    [Header("Enemy Drops")]
    [Space]
    [SerializeField]
    int minGold;
    [SerializeField]
    int maxGold;

    private float currentHealth;

    [HideInInspector]
    public int dealtPhysicalDamage;
    [HideInInspector]
    public int dealtMagicalDamage;

    #region Properties

    public int GetMinPhysicalDamage => minPhysicalDamage;
    public int GetMaxPhysicalDamage => maxPhysicalDamage;
    public int GetMinMagicalDamage => minMagicalDamage;
    public int GetMaxMagicalDamage => maxMagicalDamage;
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public int GetMinGold => minGold;
    public int GetMaxGold => maxGold;

    #endregion

    public void SetHealth()
    {
        currentHealth = maxHealth;
    }

    public bool TakeDamage(int physicalDamage, int magicalDamage)
    {
        int finalDamage = 0;
        finalDamage = CalculateMagicalDamage(magicalDamage) + CalculatePhysicalDamage(physicalDamage);
        currentHealth -= finalDamage;

        if (currentHealth <= 0) return true;
        else return false;
    }

    public int CalculatePhysicalDamage(int physicalDamage)
    {
        physicalDamage -= physicalResistance;
        int finalPhysicalDamage = Mathf.Clamp(physicalDamage, 0, 99999);
        dealtPhysicalDamage = finalPhysicalDamage;

        return finalPhysicalDamage;
    }

    public int CalculateMagicalDamage(int magicalDamage)
    {
        magicalDamage -= magicalResistance;
        int finalMagicalDamage = Mathf.Clamp(magicalDamage, 0, 99999);
        dealtMagicalDamage = finalMagicalDamage;

        return finalMagicalDamage;
    }
}
