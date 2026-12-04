
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 5f;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float stopDistance = 1f;

    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Animator anim;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private float knockbackUpForce = 2f;
    [SerializeField] private float knockbackDuration = 0.25f;

    [Header("Health")]
    [SerializeField] private int health = 5;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private float attackWindup = 0.4f;
    [SerializeField] private float attackRecovery = 0.3f;

    private bool isAttacking;

    private bool isGrounded;

    private bool isKnockedBack;

    private bool isChasing;
    private float nextAttackTime;

    private PlayerHealth playerHealth;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (sprite == null)
            sprite = GetComponent<SpriteRenderer>();

        if (anim == null)
            anim = GetComponent<Animator>();

        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        isChasing = distance <= detectionRange;
    }

    private void FixedUpdate()
    {
        if (isKnockedBack)
        return;

        if (player == null || !isChasing)
        {
            StopMovement();
            return;
        }

        float distanceX = player.position.x - transform.position.x;
        float distanceY = Mathf.Abs(player.position.y - transform.position.y);

        // Verifica se o Player está perto o suficiente para o ataque
        if (Mathf.Abs(distanceX) <= attackRange && distanceY <= 1.2f)
        {
            StopMovement();
            AttackPlayer();
            return;
        }

        ChasePlayer();
    }

    private void ChasePlayer()
    {
        float distanceX = player.position.x - transform.position.x;

        if (Mathf.Abs(distanceX) <= stopDistance)
        {
            StopMovement();
            return;
        }

        float direction = Mathf.Sign(distanceX);

        rb.linearVelocity = new Vector2(
            direction * moveSpeed,
            rb.linearVelocity.y
        );

        if (sprite != null)
            sprite.flipX = direction < 0;

        if (anim != null)
            anim.SetBool("isWalking", true);
    }

    private void AttackPlayer()
{
    StopMovement();

    if (isAttacking || Time.time < nextAttackTime)
        return;

    StartCoroutine(AttackRoutine());
}
    private System.Collections.IEnumerator AttackRoutine()
{
    isAttacking = true;

    nextAttackTime = Time.time + attackCooldown;

    // Inicia a animação de ataque
    if (anim != null)
        anim.SetTrigger("Attack");

    // Aguarda o momento do impacto
    yield return new WaitForSeconds(attackWindup);

    // Confere se o Player continua próximo
    float distanceX = Mathf.Abs(player.position.x - transform.position.x);
    float distanceY = Mathf.Abs(player.position.y - transform.position.y);

    if (distanceX <= attackRange && distanceY <= 1.2f)
    {
        if (playerHealth != null)
            playerHealth.TakeDamage(attackDamage, transform);
    }

    // Tempo de recuperação
    yield return new WaitForSeconds(attackRecovery);

    isAttacking = false;
}
    private void StopMovement()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (anim != null)
            anim.SetBool("isWalking", false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
    
    
    public void ApplyHit(int damage, Transform attacker)
{
    if (isKnockedBack)
        return;

    health -= damage;

    Debug.Log("Inimigo recebeu Hit! Vida: " + health);

    // Ativa a animação de dano
    if (anim != null)
        anim.SetTrigger("Hurt");

    // Calcula a direção para longe do atacante
    float direction = Mathf.Sign(transform.position.x - attacker.position.x);

    if (direction == 0)
        direction = 1f;

    // Aplica o impulso
    rb.linearVelocity = new Vector2(
        direction * knockbackForce,
        knockbackUpForce
    );

    StartCoroutine(KnockbackRoutine());

    if (health <= 0)
    {
        Destroy(gameObject);
    }
}

    private System.Collections.IEnumerator KnockbackRoutine()
    {
        isKnockedBack = true;

        yield return new WaitForSeconds(knockbackDuration);

        // Aguarda o inimigo tocar o chão
        while (!isGrounded)
        {
            yield return null;
        }

        isKnockedBack = false;
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayer.value) != 0)
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayer.value) != 0)
        {
            isGrounded = false;
        }
    }
    public void SetTarget(Transform target)
{
    player = target;

    if (player != null)
        playerHealth = player.GetComponent<PlayerHealth>();
}
}

