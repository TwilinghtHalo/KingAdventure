using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Opossum : MonoBehaviour
{
    [SerializeField] private float speed = 1.6f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float turnCooldown = 0.2f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Collider2D col;
    private int dir = -1;
    private float turnTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetBodyCollider();
    }

    private void FixedUpdate()
    {
        turnTimer -= Time.fixedDeltaTime;

        if (turnTimer <= 0f && (WallAhead() || LedgeAhead()))
        {
            dir = -dir;
            turnTimer = turnCooldown;
        }

        rb.velocity = new Vector2(dir * speed, rb.velocity.y);
        if (sr != null) sr.flipX = dir > 0;   // 原图朝左
    }

    private Collider2D GetBodyCollider()
    {
        foreach (var c in GetComponents<Collider2D>())
        {
            if (!c.isTrigger) return c;
        }
        return GetComponent<Collider2D>();
    }

    private bool WallAhead()
    {
        if (col == null) return false;

        Bounds b = col.bounds;
        float dist = b.extents.x + 0.05f;
        return Physics2D.Raycast(b.center, Vector2.right * dir, dist, groundLayer);
    }

    private bool LedgeAhead()
    {
        if (col == null) return false;

        Bounds b = col.bounds;
        Vector2 origin = new Vector2(b.center.x + dir * (b.extents.x + 0.05f), b.min.y + 0.05f);
        return !Physics2D.Raycast(origin, Vector2.down, 0.4f, groundLayer);
    }
}