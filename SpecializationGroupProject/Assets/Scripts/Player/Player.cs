using UnityEngine;
using System;

public class Player : MonoBehaviour
{
    [Header("Player Stats")]
    [Space]
    public int minPhysicalDamage;
    public int maxPhysicalDamage;
    public int minMagicalDamage;
    public int maxMagicalDamage;
    public float maxHealth;
    public int magicalResistance;
    public int physicalResistance;
    private float currentHealth;

    [HideInInspector]
    public int dealtPhysicalDamage;
    [HideInInspector]
    public int dealtMagicalDamage;

    #region Properties

    public float CurrentHealth => currentHealth;

    #endregion

    private void Start()
    {
        SetHealth();
    }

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
