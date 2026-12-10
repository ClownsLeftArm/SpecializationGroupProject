using UnityEngine;

namespace Player
{
    public class Player : MonoBehaviour
    {
        [Header("Player Stats")]
        public float damage;
        public float maxHealth;
        private float currentHealth;

        public float Damage => damage;
        public float MaxHealth => maxHealth;
        public float CurrentHealth => currentHealth;

        private void Start()
        {
            SetHealth();
        }

        public void SetHealth()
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
}
