using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HealthDisplay : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    public Image[] hearts;

    public PlayerHealth playerHealth;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHearts();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            StartCoroutine(DieReset());
        }  
        UpdateHearts();
    }

    public void Kill()
    {
        currentHealth = 0;
        StartCoroutine(DieReset()); 
        UpdateHearts();
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHearts();
    }

    public void AddHealth(int amount)
    {
        maxHealth += amount;
        currentHealth = maxHealth;
        UpdateHearts();
    }

    public void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
            if(i < maxHealth)
            {
                hearts[i].enabled = true;
            }
            else
            {
                hearts[i].enabled = false;
            }
        }
    }

    private IEnumerator DieReset()
    {
        yield return new WaitForSeconds(1f);
        currentHealth = maxHealth;
        UpdateHearts();
    }

}
