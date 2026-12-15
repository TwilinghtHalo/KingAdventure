using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Image fill;
    private Enemy enemy;
    private void Awake()
    {
        enemy = GetComponentInParent<Enemy>();
    }
    private void OnEnable()
    {
        enemy.OnHealthChange += UpdateHealthBar;
    }
    private void Start()
    {
        UpdateHealthBar(enemy.CurrentHealth, enemy.MaxHealth);

    }
    private void OnDisable()
    {
        enemy.OnHealthChange -= UpdateHealthBar;
    }


    private void UpdateHealthBar(int currentHealth,int maxHealth)
    {
        fill.fillAmount = (float)currentHealth / maxHealth;
    }
}
