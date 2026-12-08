using System;
using UnityEngine;
using UnityEngine.Events;

public class CharacterHealth : MonoBehaviour
{
   public Action OnDeath;
   
   public Action<int> OnHealthChange;
   
   [SerializeField]
   private int maxHealth = 100;
   
   private int currentHealth;

   public bool isDead;

   public void Initialize()
   {
      currentHealth = maxHealth;
      UpdateHealthChangeEvent();
      isDead = false;
   }
   public void TakeDamage(int damage)
   {
      currentHealth -= damage;
      if (currentHealth <= 0 && !isDead)
      {
         OnDeath.Invoke();
         isDead = true;
      }
      UpdateHealthChangeEvent();
   }

   public void OnHeal(int heal)
   {
      currentHealth += heal;
      if (currentHealth > maxHealth)
      {
         currentHealth = maxHealth;
      }

      UpdateHealthChangeEvent();
   }

   private void UpdateHealthChangeEvent()
   {
      OnHealthChange?.Invoke(currentHealth);
   }
   
}
