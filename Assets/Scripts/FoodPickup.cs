using UnityEngine;

public class FoodPickup : MonoBehaviour
{
    [Header("Variações da comida")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] foodVariations;

    [Header("Recuperação de vida")]
    [SerializeField] private int healingAmount = 1;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (foodVariations.Length > 0)
        {
            int randomIndex = Random.Range(0, foodVariations.Length);
            spriteRenderer.sprite = foodVariations[randomIndex];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        playerHealth.Heal(healingAmount);
        Destroy(gameObject);
    }
}
