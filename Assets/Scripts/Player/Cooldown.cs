using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum SkillType
{
    BasicAttack__J,
    Blink__L
}
public class CooldownManager : MonoBehaviour
{
    private Dictionary<SkillType, float> cooldowns = new Dictionary<SkillType, float>();
}
