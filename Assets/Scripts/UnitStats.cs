using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitStats : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 100;
    public int currentHealth;
    public int attackDamage = 10;
    public float attackRange = 0.8f;
    public float attackRate = 1f; 
    public bool isDog = true;

    private float attackCooldown = 0f;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (attackCooldown > 0)
            attackCooldown -= Time.deltaTime;
    }

    public bool CanAttack()
    {
        return attackCooldown <= 0f;
    }

    public void TryAttack(UnitStats target)
    {
        if (target == null || target == this) return;

        if (CanAttack())
        {
            target.TakeDamage(attackDamage);

            attackCooldown = 1f / attackRate;

            Debug.Log($"{name} dealt {attackDamage} to {target.name}. Target HP: {target.currentHealth}");
        }
    }

    public void TakeDamage(int dmg)
    {
        currentHealth -= dmg;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log($"{name} died!");
        Destroy(gameObject);
    }
}

