using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private int health;

    [Header("UI - Barra de Vida por Sprites")]
    [SerializeField] private UnityEngine.UI.Image healthBarImage;
    [SerializeField] private Sprite[] healthSprites;

    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 1f;

    [Header("Death Scene")]
    [SerializeField] private string deathSceneName = "Death";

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
    SceneManager.LoadScene(deathSceneName);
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
    if (healthBarImage != null && healthSprites.Length > 0)
    {
        int index = maxHealth - health;

        index = Mathf.Clamp(index, 0, healthSprites.Length - 1);

        healthBarImage.sprite = healthSprites[index];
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