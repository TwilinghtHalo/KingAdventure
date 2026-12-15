using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;

    [SerializeField] private int currentHealth;
    public int CurrentHealth => currentHealth;
    private int maxHealth;
    public int MaxHealth => maxHealth;

    public event Action<int, int> OnHealthChange;


    private void Awake()
    {
        Initialize();
    }
    private void OnEnable()
    {
        currentHealth = maxHealth;
        EnemyManager.Register(this);
        OnHealthChange?.Invoke(currentHealth, maxHealth);

    }
    private void OnDisable()
    {
        EnemyManager.Unregister(this);
    }


    private void Initialize()
    {
        maxHealth = enemyData.maxHealth;

    }
    public int Damage => enemyData != null ? enemyData.damage : 1;

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
        {
            return;
        }
        currentHealth -= damage;
        OnHealthChange?.Invoke(currentHealth, maxHealth);
        if(currentHealth<=0)
        {
            Die();
        }


    }
    private void Die()
    {
        EnemyManager.Unregister(this);
        if (Backpack.Instance != null) Backpack.Instance.DropRandomPotion(transform.position);

        if (EnemyManager.Instance != null && EnemyManager.Instance.AliveCount == 0 && GameEndUI.Instance != null)
            GameEndUI.Instance.ShowVictory();
        Destroy(gameObject);
    }

    public void Tick(float delaTime)
    {

    }
}
