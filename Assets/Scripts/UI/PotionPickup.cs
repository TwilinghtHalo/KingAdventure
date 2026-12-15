using System.Collections.Generic;
using UnityEngine;

public enum PotionType
{
    Heal,
    Speed
}

public class PotionPickup : MonoBehaviour
{
    public static readonly List<PotionPickup> All = new List<PotionPickup>();

    public PotionType type;

    private void OnEnable()
    {
        if (!All.Contains(this)) All.Add(this);
    }

    private void OnDisable()
    {
        All.Remove(this);
    }
}