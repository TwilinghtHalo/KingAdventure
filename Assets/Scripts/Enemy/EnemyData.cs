using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyAIType
{
    Patroller,
    Jumper,
    Flyer
}

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Game/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("基础")]
    public GameObject enemyPrefab;
    public string displayName;
    public int maxHealth = 10;
    public int damage = 1;

    [Header("AI")]
    public EnemyAIType aiType = EnemyAIType.Patroller;
    public float speed = 2f;
    public float chaseSpeed = 3f;
    public float detectRange = 8f;
    public float attackRange = 1.4f;
    public float attackCooldown = 1f;
    public LayerMask groundLayer;
    public LayerMask playerLayer;

    [Header("Frog 专用")]
    public float windupTime = 0.4f;
    public float leapForce = 9f;
    public float idleTime = 1.2f;

    [Header("Eagle 专用")]
    public float hoverAmplitude = 0.8f;
    public float hoverSpeed = 1.6f;
}