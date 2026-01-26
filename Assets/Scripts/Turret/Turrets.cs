using System.Collections.Generic;
using UnityEngine;

public class Turrets : MonoBehaviour
{
    [Header("Tower Stats")]
    public float range = 5f;
    public float fireRate = 1f;
    public int damage = 10;
    
    [Header("References")]
    public Transform turretHead;
    public Transform firePoint;
    public GameObject projectilePrefab;
    
    [Header("Visuals")]
    public LineRenderer rangeIndicator;
    public Color rangeColor = new Color(1f, 0f, 0f, 0.3f);
    
    private Transform currentTarget;
    private float fireTimer;
    private List<Transform> enemiesInRange = new List<Transform>();
    private TurretObject turretObject;
    public ParticleSystem shootEffect;

    void Start()
    {
        fireTimer = 0f;
        turretObject = GetComponent<TurretObject>();

        // Range indicator setup
        if (rangeIndicator != null)
        {
            SetupRangeIndicator();
        }
    }

    void Update()
    {
        if (turretObject == null || !turretObject.locked) return;
        
        UpdateEnemiesInRange();
        AcquireTarget();
        
        if (currentTarget != null)
        {
            RotateTurretToTarget();
            
            fireTimer += Time.deltaTime;
            if (fireTimer >= 1f / fireRate)
            {
                Fire();
                fireTimer = 0f;
            }
        }
    }

    void UpdateEnemiesInRange()
    {
        enemiesInRange.Clear();
        
        Collider[] colliders = Physics.OverlapSphere(transform.position, range);
        
        Debug.Log($"🔍 Tower scanning... Found {colliders.Length} colliders in range");
        
        foreach (var col in colliders)
        {
            // Önce kendinde bak
            EnemyScript enemy = col.GetComponent<EnemyScript>();
            
            // Yoksa parent'ta bak
            if (enemy == null)
                enemy = col.GetComponentInParent<EnemyScript>();
            
            // Yoksa child'larda bak
            if (enemy == null)
                enemy = col.GetComponentInChildren<EnemyScript>();
            
            if (enemy != null)
            {
                // Enemy'nin root transform'unu ekle
                Transform enemyRoot = enemy.transform;
                
                if (!enemiesInRange.Contains(enemyRoot))
                {
                    enemiesInRange.Add(enemyRoot);
                    Debug.Log($"✅ Enemy found: {enemyRoot.gameObject.name}");
                }
            }
        }
        
        Debug.Log($"🎯 Total enemies in range: {enemiesInRange.Count}");
    }

    void AcquireTarget()
    {
        // Eğer mevcut hedef yoksa veya menzil dışına çıktıysa yeni hedef bul
        if (currentTarget == null || !enemiesInRange.Contains(currentTarget))
        {
            currentTarget = GetClosestEnemy();
        }
    }

    Transform GetClosestEnemy()
    {
        Transform closest = null;
        float minDist = Mathf.Infinity;
        
        foreach (var enemy in enemiesInRange)
        {
            if (enemy == null) continue;
            
            float dist = Vector3.Distance(transform.position, enemy.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = enemy;
            }
        }
        
        return closest;
    }

    void RotateTurretToTarget()
    {
        if (turretHead == null || currentTarget == null) return;
        
        Vector3 direction = (currentTarget.position - turretHead.position).normalized;
        direction.y = 0; // Sadece yatay eksende dönüş
        
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            turretHead.rotation = Quaternion.Slerp(turretHead.rotation, lookRotation, Time.deltaTime * 10f);
        }
    }

    void Fire()
    {
        Debug.Log("🔥 FIRING!");
          shootEffect?.Play();
        if (projectilePrefab == null)
        {
            Debug.LogError("❌ Projectile prefab is NULL!");
            return;
        }
        
        if (firePoint == null)
        {
            Debug.LogError("❌ Fire point is NULL!");
            return;
        }
        
        if (currentTarget == null)
        {
            Debug.LogError("❌ Current target is NULL!");
            return;
        }
        
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
      

        Debug.Log($"✅ Projectile spawned at {firePoint.position}");
        
        Projectile proj = projectile.GetComponent<Projectile>();
        if (proj != null)
        {
            proj.Initialize(currentTarget, damage);
            Debug.Log("✅ Projectile initialized with target");
        }
        else
        {
            Debug.LogError("❌ Projectile script not found on prefab!");
        }
    }

    void SetupRangeIndicator()
    {
        rangeIndicator.useWorldSpace = true;
        rangeIndicator.widthMultiplier = 0.1f;
        rangeIndicator.positionCount = 50;
        
        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = rangeColor;
        rangeIndicator.material = mat;
        
        // Çember çiz
        float angle = 0f;
        for (int i = 0; i < 50; i++)
        {
            float x = Mathf.Cos(angle) * range;
            float z = Mathf.Sin(angle) * range;
            
            rangeIndicator.SetPosition(i, transform.position + new Vector3(x, 0.1f, z));
            angle += (2f * Mathf.PI) / 50f;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
        
        if (currentTarget != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, currentTarget.position);
        }
    }
}