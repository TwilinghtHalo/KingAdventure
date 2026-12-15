using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public static PlayerControl Instance { get; private set; }

    [Header("跳跃")]
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private int maxAirJump;


    [Header("地面检测")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float checkRadius = 0.12f;

    [Header("跳跃缓冲")]
    [SerializeField] private float jumpBufferTime;
    [SerializeField] private float coyoteTime = 0.1f;






    private float h;
    public float Horizontal => h;
    private bool isGround;
    private int airJumpLeft;
    private float coyoteTimer;
    private SpriteRenderer sr;


    private float jumpBufferTimerK;


    private float speedMultiplier = 1f;


    private float speedBoostTimer;
    private void Awake()
    {
        Instance = this;
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        airJumpLeft = maxAirJump;
    }
    void Update()
    {
        InputKey();
        PlayAction();

        if (speedBoostTimer > 0f)
        {
            speedBoostTimer -= Time.deltaTime;
            if (speedBoostTimer <= 0f) speedMultiplier = 1f;
        }
    }


    private void FixedUpdate()
    {
        CheckGround();
        MovePlayer();
    }

    private void InputKey()
    {
        h = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.K))
        {
            jumpBufferTimerK = jumpBufferTime;
        }

        if (Input.GetKeyDown(KeyCode.S) && Backpack.Instance != null)
        {
            Backpack.Instance.TryPickup(transform.position);
        }
    }
    private void MovePlayer()
    {
        rb.velocity = new Vector2(speed * speedMultiplier * h, rb.velocity.y);
        bool canJump = isGround || airJumpLeft > 0;

        if (canJump && jumpBufferTimerK > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpBufferTimerK = 0f;
            if (isGround)
            {
                isGround = false;
                coyoteTimer = 0f;
            }
            else
            {
                airJumpLeft--;
            }
        }
        if (jumpBufferTimerK > 0f)
        {
            jumpBufferTimerK -= Time.fixedDeltaTime;
        }
    }
    public void ApplySpeedBoost(float multiplier, float duration)
    {
        speedMultiplier = multiplier;
        speedBoostTimer = duration;
    }

    private void CheckGround()
    {
        bool groundNow = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        if (groundNow && rb.velocity.y < 0.01f)
        {
            coyoteTimer = coyoteTime;
            airJumpLeft = maxAirJump;
        }
        else if (coyoteTimer > 0f)
        {
            coyoteTimer -= Time.fixedDeltaTime;
        }
        isGround = coyoteTimer > 0f;
    }
    private void PlayAction()
    {
        if (Mathf.Abs(h) > 0.01f)
        {
            sr.flipX = h < 0f;
        }
    }
}
