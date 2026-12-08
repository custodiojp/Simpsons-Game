
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;


    [Header("Entry Settings")]
    [SerializeField] private bool useEntry = false;
    [SerializeField] private Transform entryTarget;

    private enum EntryAxis
   {
    Horizontal,
    Vertical
    }

    [SerializeField] private EntryAxis entryAxis = EntryAxis.Horizontal;
    [SerializeField] private float entrySpeed = 3f;
    [SerializeField] private float entryTolerance = 0.05f;

private bool isEntering;
private float originalGravityScale;


    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 5f;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float stopDistance = 1f;

    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackWindup = 0.4f;
    [SerializeField] private float attackRecovery = 0.3f;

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

    [Header("Food Drop")]
    [SerializeField] private GameObject foodPrefab;

    [Range(0f, 100f)]
    [SerializeField] private float foodDropChance = 35f;

    [Header("Death Effect")]
    [SerializeField] private float deathDelay = 0.5f;
    [SerializeField] private int blinkCount = 3;
    [SerializeField] private float blinkInterval = 0.12f;

    private bool isAttacking;
    private bool isGrounded;
    private bool isKnockedBack;
    private bool isChasing;
    private bool isDead;

    private float nextAttackTime;

    private PlayerHealth playerHealth;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
        
        originalGravityScale = rb.gravityScale;

        if (sprite == null)
            sprite = GetComponent<SpriteRenderer>();

        if (anim == null)
            anim = GetComponent<Animator>();

        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();
    }

    private void Start()
    {
    isEntering = useEntry && entryTarget != null;

    if (isEntering)
     {
        isChasing = false;
        rb.linearVelocity = Vector2.zero;

        // Se a entrada for vertical, desativa a gravidade temporariamente.
        if (entryAxis == EntryAxis.Vertical)
            rb.gravityScale = 0f;
     }
    }

    private void Update()
{
    if (isDead || isEntering || player == null)
        return;

    float distance = Vector2.Distance(
        transform.position,
        player.position
    );

    isChasing = distance <= detectionRange;
}

    private void FixedUpdate()
{
    if (isDead || isKnockedBack)
        return;

    // Primeiro verifica se o inimigo ainda está entrando.
    if (isEntering)
    {
        MoveToEntry();
        return;
    }

    if (player == null || !isChasing)
    {
        StopMovement();
        return;
    }

    float distanceX = player.position.x - transform.position.x;
    float distanceY = Mathf.Abs(player.position.y - transform.position.y);

    if (Mathf.Abs(distanceX) <= attackRange && distanceY <= 1.2f)
    {
        StopMovement();
        AttackPlayer();
        return;
    }

    ChasePlayer();
}


private void MoveToEntry()
{
    Vector2 targetPosition = entryTarget.position;

    // Limita o movimento ao eixo escolhido.
    if (entryAxis == EntryAxis.Horizontal)
    {
        targetPosition.y = rb.position.y;
    }
    else
    {
        targetPosition.x = rb.position.x;
    }

    // Calcula a próxima posição.
    Vector2 nextPosition = Vector2.MoveTowards(
        rb.position,
        targetPosition,
        entrySpeed * Time.fixedDeltaTime
    );

    rb.MovePosition(nextPosition);

    // Animação de caminhada.
    if (anim != null)
        anim.SetBool("isWalking", true);

    // Vira o inimigo quando a entrada é horizontal.
    if (entryAxis == EntryAxis.Horizontal && sprite != null)
    {
        float direction = targetPosition.x - rb.position.x;

        if (Mathf.Abs(direction) > 0.01f)
            sprite.flipX = direction < 0;
    }

    // Verifica se chegou ao destino.
    
if (Vector2.Distance(nextPosition, targetPosition) <= entryTolerance)
{
    isEntering = false;

    rb.position = targetPosition;
    rb.linearVelocity = Vector2.zero;

    if (entryAxis == EntryAxis.Vertical)
        rb.gravityScale = originalGravityScale;

    if (anim != null)
    {
        anim.SetBool("isWalking", false);
    }

    Debug.Log("Entrada finalizada! EnemyAI ativada.");
}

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

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        if (anim != null)
            anim.SetTrigger("Attack");

        yield return new WaitForSeconds(attackWindup);

        if (player == null || isDead)
            yield break;

        float distanceX = Mathf.Abs(
            player.position.x - transform.position.x
        );

        float distanceY = Mathf.Abs(
            player.position.y - transform.position.y
        );

        if (distanceX <= attackRange && distanceY <= 1.2f)
        {
            if (playerHealth != null)
                playerHealth.TakeDamage(attackDamage, transform);
        }

        yield return new WaitForSeconds(attackRecovery);

        isAttacking = false;
    }

    private void StopMovement()
    {
        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );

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
    if (isDead)
        return;

    health -= damage;

    Debug.Log("VIDA ATUAL DO INIMIGO: " + health);
    Debug.Log("DANO RECEBIDO: " + damage);

    // Verifica primeiro se o inimigo morreu
    if (health <= 0)
    {
        Debug.Log("VIDA CHEGOU A ZERO! CHAMANDO DIE!");
        Die();
        return;
    }

    // Se já estiver sofrendo knockback,
    // não aplica outro impulso.
    if (isKnockedBack)
        return;

    if (anim != null)
        anim.SetTrigger("Hurt");

    float direction = 1f;

    if (attacker != null)
    {
        direction = Mathf.Sign(
            transform.position.x - attacker.position.x
        );
    }

    if (direction == 0)
        direction = 1f;

    rb.linearVelocity = new Vector2(
        direction * knockbackForce,
        knockbackUpForce
    );

    StartCoroutine(KnockbackRoutine());
}


    private void Die()
{
    if (isDead)
        return;

    Debug.Log("TESTE DEFINITIVO - DIE NOVO EXECUTADO!");

    isDead = true;
    isKnockedBack = true;
    isAttacking = false;

    StopAllCoroutines();

    rb.linearVelocity = Vector2.zero;

    if (anim != null)
    {
        anim.SetBool("isWalking", false);
        anim.SetTrigger("Hurt");
    }

    StartCoroutine(DeathRoutine());
}

    

private IEnumerator DeathRoutine()
{
    Debug.Log("DEATH ROUTINE INICIADA!");
    // Aguarda antes de começar a piscar.
    yield return new WaitForSecondsRealtime(deathDelay);

    // Faz o inimigo piscar.
    yield return new WaitForSecondsRealtime(0.1f);

    // Faz o inimigo piscar.
    for (int i = 0; i < blinkCount; i++)
    {
        if (sprite != null)
            sprite.enabled = false;

        yield return new WaitForSecondsRealtime(blinkInterval);

        if (sprite != null)
            sprite.enabled = true;

        yield return new WaitForSecondsRealtime(blinkInterval);
    }

    // Garante que o sprite termine visível.
    if (sprite != null)
        sprite.enabled = true;

    Debug.Log("PISCADAS FINALIZADAS!");

    // Verifica a chance de dropar comida.
    if (foodPrefab != null)
    {
        float randomChance = Random.Range(0f, 100f);

        Debug.Log("Chance sorteada: " + randomChance);

        if (randomChance < foodDropChance)
        {
            Instantiate(
                foodPrefab,
                transform.position,
                Quaternion.identity
            );

            Debug.Log("COMIDA CRIADA!");
        }
        else
        {
            Debug.Log("SEM DROP NESTA MORTE!");
        }
    }
    else
    {
        Debug.LogError("FoodPrefab não foi atribuído!");
    }

    Destroy(gameObject);
}


    private IEnumerator KnockbackRoutine()
    {
        isKnockedBack = true;

        yield return new WaitForSeconds(knockbackDuration);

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

public void SetEntryTarget(Transform target)
{
    if (target == null)
        return;

    entryTarget = target;
    useEntry = true;
}

}
