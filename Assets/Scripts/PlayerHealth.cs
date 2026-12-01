
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int health = 5;

    public void TakeDamage(int damage)
    {
        health -= damage;

        Debug.Log("Player recebeu dano! Vida restante: " + health);

        if (health <= 0)
        {
            PlatformController controller = GetComponent<PlatformController>();

            if (controller != null)
                controller.Die();
            else
                Destroy(gameObject);
        }
    }
}
