using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth {  get; private set; }

    public int mana = 500;
    public int currentMana { get; private set; }
    //public Stat damage;
    //public Stat armor;

    private void Awake()
    {
        currentHealth = maxHealth;
        currentMana = mana;
    }

    public void TakeDamage(int damage)
    {
        //damage -= armor.GetValue();
        //damage = Mathf.Clamp(damage, 0,int.MaxValue);

        StartCoroutine(DoDamage(damage));

        currentHealth -= damage;

        if(currentHealth <= 0)
        {
            Die();
        }
    }

    public IEnumerator DoDamage(int damage1)
    {
        yield return new WaitForSeconds(1); 

        damage1 = Mathf.Clamp(damage1, 0, int.MaxValue);
    }

    public virtual void Die() 
    {
        Debug.Log(transform.name + " dead");
    }
}
