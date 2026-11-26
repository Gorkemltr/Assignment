using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyController : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public Animator animator;
    public Image healthBarFill;
    public TMP_Text healthText;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void PlayAttack()
    {
        if (currentHealth > 0)
        {
            animator.SetTrigger("Attack");
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
        {
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            animator.ResetTrigger("Attack");
            animator.ResetTrigger("Hurt");
            animator.SetTrigger("Death");
        }
        else
        {
            animator.SetTrigger("Hurt");
        }

        UpdateHealthUI();
    }

    public void UpdateHealthUI()
    {
        healthBarFill.fillAmount =
            (float)currentHealth / maxHealth;

        healthText.text =
            currentHealth + " / " + maxHealth;
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }
}