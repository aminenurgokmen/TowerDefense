using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public float speed = 3f;
    public int damage = 10;
    [Header("Kaç saniyede bir Attack yapsın")]
    public float attackCooldown = 1f;
    private float lastAttackTime;
    Transform endPosition;
    public ParticleSystem attackEffect;
    private Vector3 attackOffset;


    void Start()
    {
        endPosition = BaseScript.instance.attackPoint;
        float radius = 1.5f;
        Vector2 randomCircle = Random.insideUnitCircle * radius;
        attackOffset = new Vector3(randomCircle.x, 0, randomCircle.y);
    }
    void Update()
    {
        Vector3 targetPos = endPosition.position + attackOffset;
        float go = Vector3.Distance(transform.position, targetPos);

        if (go > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
            transform.LookAt(targetPos);
        }



        else
        {
            if (Time.time - lastAttackTime >= attackCooldown)
            {
                Attack();
                lastAttackTime = Time.time;
            }
        }
    }

    void Attack()
    {

        BaseScript.instance.TakeDamage(damage);
        attackEffect.Play();

    }
}
