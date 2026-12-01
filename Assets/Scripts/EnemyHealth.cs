using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int health = 3;

    public void TakeDamage(int damage)
    {
        health -= damage;

        Debug.Log("Inimigo recebeu dano! Vida restante: " + health);

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}