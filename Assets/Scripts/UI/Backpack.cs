using UnityEngine;
using UnityEngine.UI;

public class Backpack : MonoBehaviour
{
    public static Backpack Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Text healCountText;
    [SerializeField] private Text speedCountText;

    [Header("Potion")]
    [SerializeField] private int healAmount = 30;
    [SerializeField] private float speedMultiplier = 1.5f;
    [SerializeField] private float speedDuration = 5f;
    [SerializeField] private Sprite healSprite;
    [SerializeField] private Sprite speedSprite;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float pickupRange = 1.5f;
    [SerializeField] private float dropRayDistance = 40f;

    private int healPotions;
    private int speedPotions;

    private void Awake()
    {
        Instance = this;
        if (panel != null) panel.SetActive(false);
    }

    private void Start()
    {
        Refresh();
    }

    // 敌人死亡时调用：在死亡位置掉一个随机药剂，落到地面上
    public void DropRandomPotion(Vector3 worldPos)
    {
        bool isHeal = Random.value < 0.5f;
        Vector3 pos = worldPos;

        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.down, dropRayDistance, groundLayer);
        if (hit.collider != null)
            pos = hit.point + new Vector2(0f, 0.5f);

        GameObject go = new GameObject(isHeal ? "HealPotion" : "SpeedPotion");
        go.transform.position = pos;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = isHeal ? healSprite : speedSprite;
        sr.sortingOrder = 15;

        PotionPickup pickup = go.AddComponent<PotionPickup>();
        pickup.type = isHeal ? PotionType.Heal : PotionType.Speed;
    }

    // 玩家按 S 时调用：捡起最近的药剂
    public void TryPickup(Vector3 from)
    {
        PotionPickup nearest = null;
        float best = pickupRange * pickupRange;

        foreach (PotionPickup p in PotionPickup.All)
        {
            if (p == null) continue;
            float d = ((Vector2)p.transform.position - (Vector2)from).sqrMagnitude;
            if (d <= best)
            {
                best = d;
                nearest = p;
            }
        }

        if (nearest == null) return;

        if (nearest.type == PotionType.Heal) healPotions++;
        else speedPotions++;

        Destroy(nearest.gameObject);
        Refresh();
    }

    public void TogglePanel()
    {
        if (panel == null) return;
        panel.SetActive(!panel.activeSelf);
    }

    public void UseHeal()
    {
        if (healPotions <= 0) return;

        var player = PlayerControl.Instance;
        if (player == null) return;

        var health = player.GetComponent<PlayerHealth>();
        if (health == null) return;
        if (health.CurrentHealth >= health.MaxHealth) return;

        health.Heal(healAmount);
        healPotions--;
        Refresh();
    }

    public void UseSpeed()
    {
        if (speedPotions <= 0) return;

        var player = PlayerControl.Instance;
        if (player == null) return;

        player.ApplySpeedBoost(speedMultiplier, speedDuration);
        speedPotions--;
        Refresh();
    }

    private void Refresh()
    {
        if (healCountText != null) healCountText.text = "回血药剂 x" + healPotions;
        if (speedCountText != null) speedCountText.text = "速度药剂 x" + speedPotions;
    }
}