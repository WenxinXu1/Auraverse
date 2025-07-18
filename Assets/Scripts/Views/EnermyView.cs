using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnermyView : MonoBehaviour
{
    [SerializeField] private TMP_Text healthText;

    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private TMP_Text attackText;

    public float AttackPower {  get; set; }

    public float MaxHealth { get; private set; }

    public float CurrentHealth { get; private set; }

    public int SpriteIdx { get; private set; }

    public Enemy Enemy { get; set; }

    public void Setup(Enemy enemy)
    {
        Enemy = enemy;
        healthText.text = enemy.Title;
        AttackPower = enemy.AttackPower;
        MaxHealth = CurrentHealth = enemy.Health;
        spriteRenderer.sprite = enemy.Image;
        SpriteIdx = enemy.SpriteIdx;
        UpdateAttackText();
        //UpdateHealthText();
    }

    private void UpdateAttackText()
    {
        attackText.text = "ATK: " + AttackPower;
    }

    private void UpdateHealthText()
    {
        healthText.text = "HP: " + CurrentHealth;
    }

    public void Damage(float damageAmount)
    {
        CurrentHealth -= damageAmount;
        if (CurrentHealth < 0)
        {
            CurrentHealth = 0;
        }
        transform.DOShakePosition(0.2f, 0.5f);
        UpdateHealthText();
    }
}
