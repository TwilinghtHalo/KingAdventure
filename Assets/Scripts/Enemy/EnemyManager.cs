using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{

    public static EnemyManager Instance { get; private set; }

    public int AliveCount => enemies.Count;

    [Header("�����")]
    [SerializeField] private Enemy[] poolPrefabs;
    [SerializeField] private int prewarmPerPrefabs = 5;
    [SerializeField] private int maxPoolSize = 50;

    [Header("����")]
    [SerializeField] private float activeRadius = 25f;
    [SerializeField] private int maxTickPerFrame = 200;

    private readonly List<Enemy> enemies = new();

    // �أ�Ԥ���� �� ����ʵ������
    private readonly Dictionary<Enemy, Queue<Enemy>> pools = new Dictionary<Enemy, Queue<Enemy>>();
    // ���飺ʵ�� �� �����ĸ�Ԥ��������
    private readonly Dictionary<Enemy, Enemy> instanceToPrefab = new Dictionary<Enemy, Enemy>();

    private Transform poolRoot;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        poolRoot = new GameObject("[EnemyPool]").transform;
        Prewarm();
    }




    public static void Register(Enemy e)
    {
        EnsureInstance();
        if (!Instance.enemies.Contains(e))
        {
            Instance.enemies.Add(e);
        }
    }

    public static void Unregister(Enemy e)
    {
        if (Instance == null)
        {
            return;
        }
        Instance.enemies.Remove(e);


    }

    private static void EnsureInstance()
    {
        if (Instance != null)
        {
            return;
        }
        Instance = FindObjectOfType<EnemyManager>();
        if (Instance == null)
        {
            var go = new GameObject("[EnemyManager]");
            Instance = go.AddComponent<EnemyManager>();
        }
    }

    private void UpdateEnemies()
    {
        float dt = Time.deltaTime;

        for (int i = enemies.Count-1; i >= 0; i--)
        {
            Enemy e = enemies[i];
            if (e == null)
            {
                enemies.RemoveAt(i);
                continue;
            }
            e.Tick(dt);
        }
    }


    private void Prewarm()
    {
        foreach (var prefab in poolPrefabs)
        {
            if (prefab == null)
            {
                continue;
            }
            var queue = new Queue<Enemy>(prewarmPerPrefabs);
            for (int i = 0; i < prewarmPerPrefabs; i++)
            {
                queue.Enqueue(CreateNew(prefab));
            }
            pools[prefab] = queue;
        }
    }

    private Enemy CreateNew(Enemy prefab)
    {
        var e = Instantiate(prefab, poolRoot);
        e.gameObject.SetActive(false);
        instanceToPrefab[e] = prefab;
        return e;
    }

    public Enemy Spawn(Enemy prefab, Vector3 position, Quaternion rotation)
    {
        if(prefab==null)
        {
            return null;
        }
        if(!pools.TryGetValue(prefab, out var queue))
        {
            pools[prefab] = queue = new Queue<Enemy>();
        }

        Enemy instance = null;

        if(queue.Count>0&&instance==null)
        {
            instance = queue.Dequeue();
        }
        if(instance==null)
        {
            instance = CreateNew(prefab);
        }
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.gameObject.SetActive(true);
        return instance;

    }

    public void Despawn(Enemy instance)
    {
        if(!instanceToPrefab.TryGetValue(instance,out var prefab))
        {
            Destroy(gameObject);
            return;
        }
        instance.gameObject.SetActive(false);
        var queue = pools[prefab];

        if(pools.Count< maxPoolSize)
        {
            queue.Enqueue(instance);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        UpdateEnemies();
    }
}
