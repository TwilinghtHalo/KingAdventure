using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private float fallDeathY = -8f;
    [SerializeField] private float contactRadius = 0.5f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float invincibleTime = 1f;
    [SerializeField] private float knockbackForce = 6f;
    [SerializeField] private float knockbackUp = 5f;

    [Header("Mana")]
    [SerializeField] private int maxMana = 100;
    [SerializeField] private float manaRegenPerSecond = 10f;

    private Rigidbody2D rb;
    [SerializeField] private int currentHealth;
    [SerializeField] private float currentMana;
    private float invincibleTimer;
    private bool isDead;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public float CurrentMana => currentMana;
    public float MaxMana => maxMana;
    public bool IsDead => isDead;

    public event Action<int, int> OnHealthChanged;
    public event Action<float, float> OnManaChanged;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        currentMana = maxMana;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    private void Update()
    {
        if (isDead) return;

        // 掉到地图下方（掉进坑里）→ 直接死亡
        if (transform.position.y < fallDeathY)
        {
            Die();
            return;
        }

        if (currentMana < maxMana && manaRegenPerSecond > 0f)
        {
            currentMana = Mathf.Min(maxMana, currentMana + manaRegenPerSecond * Time.deltaTime);
            OnManaChanged?.Invoke(currentMana, maxMana);
        }
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        if (invincibleTimer > 0f)
        {
            invincibleTimer -= Time.fixedDeltaTime;
            return;
        }

        var hit = Physics2D.OverlapCircle(transform.position, contactRadius, enemyLayer);
        if (hit == null) return;

        var enemy = hit.GetComponentInParent<Enemy>();
        int damage = enemy != null ? enemy.Damage : 1;
        TakeDamage(damage, hit.ClosestPoint(transform.position));
    }

    public bool TryUseMana(float amount)
    {
        if (isDead || amount <= 0f) return false;
        if (currentMana < amount) return false;

        currentMana -= amount;
        OnManaChanged?.Invoke(currentMana, maxMana);
        return true;
    }

    public void Heal(int amount)
    {
        if (isDead || amount <= 0) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int amount, Vector2 from)
    {
        if (isDead || invincibleTimer > 0f) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        invincibleTimer = invincibleTime;

        Vector2 dir = ((Vector2)transform.position - from).normalized;
        if (rb != null)
            rb.velocity = new Vector2(dir.x * knockbackForce, knockbackUp);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        currentHealth = 0;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        Debug.Log("玩家死亡");
        if (GameEndUI.Instance != null) GameEndUI.Instance.ShowDefeat();
    }
}