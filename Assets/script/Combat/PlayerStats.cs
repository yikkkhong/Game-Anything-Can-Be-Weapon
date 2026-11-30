using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : CharacterStats
{
    public HealthBar healthBar;
    public Image lowHealthShow;

    // Start is called before the first frame update
    void Start()
    {
        healthBar.SetMaxHealth(maxHealth);
        lowHealthShow.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        healthBar.SetHealth(currentHealth);

        if(currentHealth <= 30)
        {
            lowHealthShow.gameObject.SetActive(true);
        }
        else if(currentHealth >30)
        {
            lowHealthShow.gameObject.SetActive(false);
        }
    }

    public override void Die()
    {
        base.Die();

        Debug.Log("You dead, now showing dead canvas");
    }
}
