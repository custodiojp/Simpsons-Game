
using UnityEngine;
using System.Collections.Generic;

public class AttackHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private HashSet<EnemyHealth> enemiesHit = new HashSet<EnemyHealth>();

    private void OnEnable()
    {
        enemiesHit.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

        if (enemy != null && !enemiesHit.Contains(enemy))
        {
            enemiesHit.Add(enemy);
            enemy.TakeDamage(damage);
        }
    }
}
