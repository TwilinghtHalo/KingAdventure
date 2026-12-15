using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSkill : MonoBehaviour
{
    [Header("basicAttack___J")]
    [SerializeField] private Vector2 attackSize;
    [SerializeField] private float attackDistance;
    [SerializeField] private int attackDamage;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float cooldown__J;
    private Cooldown Timer__J;
    private readonly HashSet<Enemy> hitEnemies = new ();


    [Header("Blink___L")]
    [SerializeField] private float moveDistance;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private float cooldown__L;
    [SerializeField] private float manaCost__L = 30f;
    private Cooldown Timer__L;

    private PlayerControl playerControl;

    private PlayerHealth playerHealth;
    private float h;
    private float facing = 1f;

    private void Awake()
    {
        playerControl = GetComponent<PlayerControl>();
        playerHealth = GetComponent<PlayerHealth>();
        CoolDownTimer();

    }
    private void Update()
    {
        TimeLeft();
        H();
        InputKey();
    }

    private void InputKey()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            bool canCast = playerHealth != null
                           && playerHealth.CurrentMana >= manaCost__L
                           && Timer__L.TryUse();

            if (canCast)
            {
                playerHealth.TryUseMana(manaCost__L);
                Blink();
            }
        }

        if (Input.GetKeyDown(KeyCode.J) && Timer__J.TryUse())
        {
            BasicAttack();
        }
    }
    private void Blink()
    {
        Vector2 boxSize = boxCollider.bounds.size;
        boxSize.y -= 0.01f;

        RaycastHit2D Hit = Physics2D.BoxCast(boxCollider.bounds.center, boxSize, 0f, new Vector2(facing, 0), moveDistance, groundLayer);
        if (Hit.collider == null)
        {
            transform.position +=  moveDistance * facing* Vector3.right;
        }
        else
        {
            transform.position = Hit.centroid;
        }
    }
    private void H()
    {
        if (Mathf.Abs(playerControl.Horizontal) > 0.01f)
        {
            h = playerControl.Horizontal;
            facing = Mathf.Sign(h);
        }
    }

    private void BasicAttack()
    {
        Vector2 center = (Vector2)transform.position + new Vector2(facing * attackDistance, 0f);

        hitEnemies.Clear();

        var hits = Physics2D.OverlapBoxAll(center, attackSize, 0f, enemyLayer);
        foreach (var col in hits)
        {
            var enemy = col.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                hitEnemies.Add(enemy);
            }
        }
        foreach (var enemy in hitEnemies)
        {
            enemy.TakeDamage(attackDamage);
        }

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        float dir = Application.isPlaying ? facing : 1f;
        Gizmos.DrawWireCube((Vector2)transform.position + new Vector2(dir * attackDistance, 0f),attackSize);
    }

    private void CoolDownTimer()
    {
        Timer__J = new Cooldown { duration = cooldown__J };
        Timer__L = new Cooldown { duration = cooldown__L };
    }
    private void TimeLeft()
    {
        Timer__J.Tick(Time.deltaTime);
        Timer__L.Tick(Time.deltaTime);
    }

}
