using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Base Settings")]
    public bool isBase = false;

    [Header("Coin Reward (given when THIS unit dies)")]
    public int coinReward = 5; 

    [HideInInspector] public UnitStats stats;

    private UnitMovementBase movement;
    private float nextAttackTime = 0f;

    void Start()
    {
        stats = GetComponent<UnitStats>();
        movement = GetComponent<UnitMovementBase>();

        if (stats == null)
        {
            Debug.LogError("Health: Missing UnitStats on " + gameObject.name);
            return;
        }

        stats.currentHealth = stats.maxHealth;
    }

    void Update()
    {
        if (stats == null) return;

        if (isBase) return;

        Health enemy = FindClosestEnemy();
        if (enemy == null)
        {
            if (movement != null) movement.SetFighting(false);
            return;
        }

        float dist = Vector2.Distance(transform.position, enemy.transform.position);
        bool inRange = dist <= stats.attackRange;

        if (movement != null) movement.SetFighting(inRange);

        if (inRange && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + (1f / stats.attackRate);
            enemy.TakeDamage(stats.attackDamage);
        }
    }

    public void TakeDamage(int amount)
    {
        if (stats == null) return;

        stats.currentHealth -= amount;

        if (stats.currentHealth <= 0)
        {
            stats.currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        
        if (!isBase && stats != null && stats.isDog == false && GameManager.I != null)
        {
            GameManager.I.AddCoins(coinReward);
        }

        if (isBase && stats != null && GameManager.I != null)
        {
            if (stats.isDog)
                GameManager.I.OnDogBaseDestroyed(); 
            else
                GameManager.I.OnCatBaseDestroyed(); 
        }

        Destroy(gameObject);
    }

    Health FindClosestEnemy()
    {
        Health[] all = FindObjectsOfType<Health>();
        Health closest = null;
        float minDist = Mathf.Infinity;

        foreach (var h in all)
        {
            if (h == this) continue;
            if (h.stats == null) continue;

            if (h.stats.isDog == stats.isDog) continue;

            float dist = Vector2.Distance(transform.position, h.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = h;
            }
        }

        return closest;
    }
}
