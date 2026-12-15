using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    [SerializeField] private Image manaFill;

    private PlayerHealth playerHealth;

    private void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogError("[PlayerHUD] 场景里找不到 PlayerHealth");
            return;
        }

        playerHealth.OnHealthChanged += HandleHealthChanged;
        playerHealth.OnManaChanged += HandleManaChanged;

        HandleHealthChanged(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        HandleManaChanged(playerHealth.CurrentMana, playerHealth.MaxMana);
    }

    private void OnDestroy()
    {
        if (playerHealth == null) return;

        playerHealth.OnHealthChanged -= HandleHealthChanged;
        playerHealth.OnManaChanged -= HandleManaChanged;
    }

    private void HandleHealthChanged(int current, int max) => SetFill(healthFill, current, max);
    private void HandleManaChanged(float current, float max) => SetFill(manaFill, current, max);

    private static void SetFill(Image image, float current, float max)
    {
        if (image == null) return;
        image.fillAmount = max > 0f ? Mathf.Clamp01(current / max) : 0f;
    }
}