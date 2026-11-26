using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BattleManager : MonoBehaviour
{
    public HeroController hero;
    public EnemyController enemy;

    public Button attack1Button;
    public Button attack2Button;
    public Button enemyAttackButton;

    public ParticleSystem hitEffect;
    public ParticleSystem deathEffect;

    public GameObject gameOverPanel;
    public TMP_Text gameOverText;

    public int attack1Damage = 10;
    public int attack2Damage = 20;
    public int enemyAttackDamage = 10;

    private bool isGameOver = false;
    private bool isAttacking = false;

    void Start()
    {
        gameOverPanel.SetActive(false);
        SetButtons(true);
    }

    public void PlayerAttack1()
    {
        if (isGameOver || isAttacking)
        {
            return;
        }

        StartCoroutine(PlayerAttackRoutine(attack1Damage));
    }

    public void PlayerAttack2()
    {
        if (isGameOver || isAttacking)
        {
            return;
        }

        StartCoroutine(PlayerAttackRoutine(attack2Damage));
    }

    public void EnemyAttack()
    {
        if (isGameOver || isAttacking)
        {
            return;
        }

        StartCoroutine(EnemyAttackRoutine());
    }

    IEnumerator PlayerAttackRoutine(int damage)
    {
        isAttacking = true;
        SetButtons(false);

        hero.PlayAttack();

        yield return new WaitForSeconds(0.3f);

        enemy.TakeDamage(damage);
        PlayHitEffect(enemy.transform);

        if (enemy.IsDead())
        {
            isGameOver = true;

            yield return new WaitForSeconds(1.4f);

            PlayDeathEffect(enemy.transform);

            yield return new WaitForSeconds(1.2f);

            ShowGameOver(true);
        }
        else
        {
            yield return new WaitForSeconds(0.7f);

            isAttacking = false;
            SetButtons(true);
        }
    }

    IEnumerator EnemyAttackRoutine()
    {
        isAttacking = true;
        SetButtons(false);

        enemy.PlayAttack();

        yield return new WaitForSeconds(0.6f);

        hero.TakeDamage(enemyAttackDamage);
        PlayHitEffect(hero.transform);

        if (hero.IsDead())
        {
            isGameOver = true;

            yield return new WaitForSeconds(2.2f);

            PlayDeathEffect(hero.transform);

            yield return new WaitForSeconds(1.2f);

            ShowGameOver(false);
        }
        else
        {
            yield return new WaitForSeconds(1.1f);

            isAttacking = false;
            SetButtons(true);
        }
    }

    void PlayHitEffect(Transform target)
    {
        hitEffect.transform.position =
            target.position + new Vector3(0, 0.8f, 0);

        hitEffect.Stop(true,
            ParticleSystemStopBehavior.StopEmittingAndClear);

        hitEffect.Play();
    }

    void PlayDeathEffect(Transform target)
    {
        deathEffect.transform.position =
            target.position + new Vector3(0, 0.4f, 0);

        deathEffect.Stop(true,
            ParticleSystemStopBehavior.StopEmittingAndClear);

        deathEffect.Play();
    }

    public void ShowGameOver(bool playerWon)
    {
        isGameOver = true;
        SetButtons(false);

        if (playerWon)
        {
            gameOverText.text = "YOU WIN!";
            gameOverText.color =
                new Color32(112, 220, 131, 255);
        }
        else
        {
            gameOverText.text = "YOU LOSE!";
            gameOverText.color =
                new Color32(241, 108, 108, 255);
        }

        gameOverPanel.SetActive(true);
    }

    void SetButtons(bool value)
    {
        attack1Button.interactable = value;
        attack2Button.interactable = value;
        enemyAttackButton.interactable = value;
    }
}