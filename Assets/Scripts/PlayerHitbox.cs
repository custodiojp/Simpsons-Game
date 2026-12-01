using UnityEngine;
using System.Collections.Generic;

public class PlayerHitbox : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private int damage = 1;
    [SerializeField] private Transform attacker;

    // Evita atingir o mesmo inimigo várias vezes
    // durante uma única ativação do hitbox.
    private HashSet<EnemyAI> enemiesHit = new HashSet<EnemyAI>();

    private void OnEnable()
    {
        enemiesHit.Clear();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyAI enemy = collision.GetComponentInParent<EnemyAI>();

        if (enemy == null)
            return;

        if (enemiesHit.Contains(enemy))
            return;

        enemiesHit.Add(enemy);

        Transform attackOrigin = attacker != null ? attacker : transform.root;

        enemy.ApplyHit(damage, attackOrigin);
    }
}