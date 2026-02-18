using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float rotationSpeed = 200f;
    
    private Transform target;
    private int damage;

    public void Initialize(Transform targetEnemy, int damageAmount)
    {
        target = targetEnemy;
        damage = damageAmount;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 direction = (target.position - transform.position).normalized;
        float distanceThisFrame = speed * Time.deltaTime;

        if (Vector3.Distance(transform.position, target.position) <= distanceThisFrame)
        {
            HitTarget();
            return;
        }

        transform.position += direction * distanceThisFrame;
        
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
    }

    void HitTarget()
    {
        EnemyScript enemy = target.GetComponent<EnemyScript>();
        if (enemy == null)
            enemy = target.GetComponentInParent<EnemyScript>();
        if (enemy == null)
            enemy = target.GetComponentInChildren<EnemyScript>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}