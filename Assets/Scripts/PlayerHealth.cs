using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private int health;

    [Header("UI")]
    [SerializeField] private Slider healthBar;

    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 1f;

    private bool isInvulnerable;
    private PlatformController controller;

    private void Awake()
    {
        controller = GetComponent<PlatformController>();
    }

    private void Start()
    {
        health = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(int damage, Transform attacker)
    {
        if (isInvulnerable || health <= 0)
            return;

        health -= damage;
        health = Mathf.Clamp(health, 0, maxHealth);

        Debug.Log("Player recebeu dano! Vida restante: " + health);

        UpdateHealthBar();

        if (health <= 0)
        {
            if (controller != null)
                controller.Die();
            else
                Destroy(gameObject);

            return;
        }

        if (controller != null)
            controller.ApplyKnockback(attacker);

        StartCoroutine(InvulnerabilityRoutine());
    }

    private System.Collections.IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;

        yield return new WaitForSeconds(invulnerabilityDuration);

        isInvulnerable = false;
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = health;
        }
    }

    public void Heal(int amount)
    {
    if (health <= 0)
        return;

    health += amount;
    health = Mathf.Clamp(health, 0, maxHealth);

    UpdateHealthBar();

    Debug.Log("Homer recuperou vida! Vida atual: " + health);
    }

}