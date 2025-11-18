using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 3f;
    public float health = 3f;
    public float recoveryTime;
    public Image overlay;

    void Update()
    {
        float healthPercent = health / maxHealth;

        Color c = overlay.color;
        c.a = 1f - healthPercent;
        overlay.color = c;

        if (health <= 0)
        {
            health = 0;
            Debug.Log("DED");
        }

        if (health >= maxHealth)
        {
            health = maxHealth;
        }

        if(health < maxHealth && recoveryTime <= 0)
        {
            health += 2 * Time.deltaTime;
        }

        if(recoveryTime > 0)
        {
            recoveryTime -= Time.deltaTime;
        }
    }

    public void DamagePlayer(int damage)
    {
        health -= damage;
        recoveryTime = 5f;
    }

    public void HealPlayer(int heal)
    {
        health += heal;
    }
}
