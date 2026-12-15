using UnityEngine;

public class Eagle : MonoBehaviour
{
    [SerializeField] private float hoverAmplitude = 0.8f;
    [SerializeField] private float hoverSpeed = 1.6f;
    [SerializeField] private float detectRange = 8f;
    [SerializeField] private float diveSpeed = 4f;
    [SerializeField] private float returnSpeed = 3f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector2 anchor;
    private float hoverTime;
    private int phase;          // 0 hover, 1 dive, 2 return

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        anchor = transform.position;
    }

    private void OnEnable()
    {
        phase = 0;
        hoverTime = 0f;
    }

    private void FixedUpdate()
    {
        var player = PlayerControl.Instance;
        hoverTime += Time.fixedDeltaTime;

        switch (phase)
        {
            case 0:   // hover
                float targetY = anchor.y + Mathf.Sin(hoverTime * hoverSpeed) * hoverAmplitude;
                rb.velocity = new Vector2(0f, (targetY - transform.position.y) * 5f);
                if (player != null && InRange(player, detectRange)) phase = 1;
                break;

            case 1:   // dive
                if (player == null) { phase = 2; break; }

                Vector2 to = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
                rb.velocity = to * diveSpeed;
                if (Mathf.Abs(to.x) > 0.01f && sr != null) sr.flipX = to.x > 0;

                if (!InRange(player, detectRange * 1.5f)) phase = 2;
                break;

            case 2:   // return
                Vector2 back = anchor - (Vector2)transform.position;
                rb.velocity = back.normalized * returnSpeed;
                if (back.magnitude < 0.3f) { phase = 0; hoverTime = 0f; }
                break;
        }
    }

    private bool InRange(PlayerControl p, float range)
        => ((Vector2)p.transform.position - (Vector2)transform.position).sqrMagnitude <= range * range;
}