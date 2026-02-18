using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyScript : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 3f;
    public float rotationSpeed = 10f;
    private List<Vector2Int> path;
    private int currentIndex = 0;
    private bool hasPath = false;
    public bool isDead = false;
    
    [Header("Combat")]
    public int maxHealth = 100;
    private int currentHealth;
    public int damage = 10;
    public ParticleSystem attackEffect;
    public ParticleSystem deathEffect;
    private Slider healthSlider;

    void Start()
    {
        currentHealth = maxHealth;
        healthSlider = GetComponentInChildren<Slider>();
        if (healthSlider != null)
        {
            healthSlider.value = 1f;
        }
    }

    void Update()
    {
        if (isDead || !hasPath || path == null || currentIndex >= path.Count)
            return;

        Vector3 target = new Vector3(path[currentIndex].x, 0f, path[currentIndex].y);

        float dist = Vector3.Distance(transform.position, target);
        if (dist > 0.05f)
        {
            // Hareket yönüne doğru dön (-X ekseni ön taraf)
            Vector3 direction = (target - transform.position).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 90f, 0);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            return;
        }
        
        currentIndex++;
        if (currentIndex >= path.Count)
        {
            Attack();
        }
    }
    
    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;
        currentHealth -= damageAmount;
        
        Debug.Log($"Enemy took {damageAmount} damage! Health: {currentHealth}/{maxHealth}");
        
//        GetComponent<AudioSource>()?.Play();
        // Update slider
        if (healthSlider != null)
        {
            healthSlider.value = (float)currentHealth / maxHealth;
            
            // Hide slider when health reaches 0
            if (currentHealth <= 0)
            {
                healthSlider.gameObject.SetActive(false);
            }
        }
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        isDead = true;
        Debug.Log("💀 Enemy killed!");
        
        deathEffect?.Play();
        GetComponentInChildren<Animator>().SetTrigger("Die");
        
        Destroy(gameObject,2f);
    }
    
    void Attack()
    {
        BaseScript.instance.TakeDamage(damage);
        
        if (attackEffect != null)
            attackEffect.Play();

        Destroy(gameObject, 0.6f);
    }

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