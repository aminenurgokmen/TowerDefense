using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public float speed = 3f;
    private List<Vector2Int> path;
    private int currentIndex = 0;
    private bool hasPath = false;
    public int damage = 10;
    public ParticleSystem attackEffect;

    void Update()
    {
        if (!hasPath || path == null || currentIndex >= path.Count)
            return;

        // hücreleri atlaya atlaya ilerliyoruz
        Vector3 target = new Vector3(path[currentIndex].x, 0.5f, path[currentIndex].y);

        float dist = Vector3.Distance(transform.position, target);
        if (dist > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            return;
        }
        currentIndex++;
        if (currentIndex >= path.Count)
        {
            Attack();

        }
    }
    void Attack()
    {
        BaseScript.instance.TakeDamage(damage);
        if (attackEffect != null)
            attackEffect.Play();

        Destroy(gameObject, .6f);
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
