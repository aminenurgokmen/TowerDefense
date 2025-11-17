using System.Collections.Generic;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 3f;
    private List<Vector2Int> path;
    private int currentIndex = 0;
    private bool hasPath = false;

    [Header("Attack")]
    public int damage = 10;
    public float attackCooldown = 1f;
    private float lastAttackTime;
    public ParticleSystem attackEffect;

    private Vector3 attackOffset;

    void Start()
    {
        // Random küçük sapma (senin önceki kodundan)
        float radius = 1.5f;
        Vector2 randomCircle = Random.insideUnitCircle * radius;
        attackOffset = new Vector3(randomCircle.x, 0, randomCircle.y);
    }

    void Update()
    {
        if (!hasPath || path == null || currentIndex >= path.Count)
            return;

        // Grid path'teki bir sonraki hücre
        Vector3 target = new Vector3(path[currentIndex].x, 0.5f, path[currentIndex].y);

        float dist = Vector3.Distance(transform.position, target);

        // Hareket
        if (dist > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            transform.LookAt(target);
            return;
        }

        // Bir sonraki node'a geç
        currentIndex++;

        // Path sonuna geldik → saldırı moduna geç
        if (currentIndex >= path.Count)
        {
            ReachBase();
        }
    }

    void ReachBase()
    {
        // Son hedef BaseScript'teki attackPoint
        Vector3 finalTarget = BaseScript.instance.attackPoint.position + attackOffset;

        float dist = Vector3.Distance(transform.position, finalTarget);

        if (dist > 0.3f)
        {
            transform.position = Vector3.MoveTowards(transform.position, finalTarget, speed * Time.deltaTime);
            transform.LookAt(finalTarget);
            return;
        }

        // Base'e ulaştı → saldır
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            Attack();
            lastAttackTime = Time.time;
        }
    }

    void Attack()
    {
        BaseScript.instance.TakeDamage(damage);
        if (attackEffect != null)
            attackEffect.Play();
    }

    // Wave Manager çağıracak
    public void SetPath(List<Vector2Int> newPath)
    {
        if (newPath == null || newPath.Count == 0)
        {
            hasPath = false;
            return;
        }

        path = newPath;
        currentIndex = 0;
        hasPath = true;
    }
}
