using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class PlatformController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;
    
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private LayerMask groundLayer;
    
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    
    [Header("Coin Settings")]
    private int coinCounter = 0;
    [SerializeField] private TextMeshProUGUI coinText;

    [Header("Animation Settings")]
    [SerializeField] private Animator Anim;

    [Header("Attack Settings")]
    [SerializeField] private GameObject HitCollider;

    [Header("Damage Settings")]
    [SerializeField] private float knockbackForce = 6f;
    [SerializeField] private float knockbackUpForce = 3f;
    [SerializeField] private float knockbackDuration = 0.35f;



    // Input Actions - using your PlayerActionMap asset
    private PlayerActionMap inputActions;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction HitAction;
    // Movement state
    private Vector2 moveInput;
    private bool isJumping;
    private bool isGrounded;
    private bool isBeingKnockedBack;
    private bool isAttacking;

    private void Awake()
    {
        // Get or add Rigidbody2D
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
        
        // Initialize input actions using YOUR PlayerActionMap asset
        inputActions = new PlayerActionMap();
        
        Anim = GetComponent<Animator>();

        moveAction = inputActions.Player.Move;
        jumpAction = inputActions.Player.Jump;
        HitAction = inputActions.Player.Hit;
    }
    
    private void OnEnable()
    {
        // Enable input actions
        moveAction.Enable();
        jumpAction.Enable();
        HitAction.Enable();
        

        // Subscribe to input events
        jumpAction.performed += OnJumpPerformed;
        jumpAction.canceled += OnJumpCanceled;
        HitAction.performed += OnHit;
    }
    
    private void OnDisable()
    {
        // Unsubscribe from input events
        jumpAction.performed -= OnJumpPerformed;
        jumpAction.canceled -= OnJumpCanceled;
        HitAction.performed -= OnHit;
        

        // Disable input actions
        moveAction.Disable();
        jumpAction.Disable();
        HitAction.Disable();
    }
    private void OnHit(InputAction.CallbackContext context)
{
    if (isAttacking || isBeingKnockedBack)
        return;

    isAttacking = true;

    // Interrompe o movimento imediatamente
    moveInput = Vector2.zero;

    rb.linearVelocity = new Vector2(
        0f,
        rb.linearVelocity.y
    );

    Anim.SetTrigger("Attack");
}

    private void Update()
    {
        // Read movement input from YOUR configured Move action
        moveInput = moveAction.ReadValue<Vector2>();
        
        // Check if grounded
        CheckGrounded();
        
        // Apply jump physics
        ApplyJumpPhysics();
    }
    
    private void FixedUpdate()
   {
        if (isBeingKnockedBack)
        return;

        if (isAttacking)
     {
        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );

        return;
     }

    MovePlayer();
    }
    
    private void CheckGrounded()
    {
        if (groundCheckPoint != null)
        {
            // Ground check using circle cast at ground check point
            Collider2D[] colliders = Physics2D.OverlapCircleAll(
                groundCheckPoint.position, 
                groundCheckRadius, 
                groundLayer
            );
            isGrounded = colliders.Length > 0;
        }
        else
        {
            // Simple ground check using raycast from center
            RaycastHit2D hit = Physics2D.Raycast(
                transform.position, 
                Vector2.down, 
                1.1f,
                groundLayer
            );
            isGrounded = hit.collider != null;
        }
        Anim.SetBool("onGround", isGrounded);
    }
    
    private void MovePlayer()
    {
        // Apply horizontal movement
        rb.linearVelocity = new Vector2(
            moveInput.x * moveSpeed,
            rb.linearVelocity.y
        );

        Anim.SetBool("isMooving", rb.linearVelocity.magnitude > 0.4f);
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();

        if (rb.linearVelocity.x > 0.4f)
        {
            sprite.flipX = false;
        }
        else if (rb.linearVelocity.x < -0.4f)
        {
            sprite.flipX = true;
        }

        if (HitCollider != null)
        {
            float direction = sprite.flipX ? -1f : 1f;

            HitCollider.transform.localPosition = new Vector3(
                0.18f * direction,
                HitCollider.transform.localPosition.y,
                HitCollider.transform.localPosition.z
            );
        }
    }
    
    private void ApplyJumpPhysics()
    {
        // Better jump physics (variable jump height)
        if (rb.linearVelocity.y < 0)
        {
            // Falling - increase gravity
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !isJumping)
        {
            // Jump button released early - reduce jump height
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }
    
    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (isGrounded)
        {
            // Apply jump force
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isJumping = true;
        }
    }
    
    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        isJumping = false;
    }
    
    // Visual debug for ground check
    private void OnDrawGizmosSelected()
    {
        if (groundCheckPoint != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);
        }
        else
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawRay(transform.position, Vector2.down * 1.1f);
        }
    }
    public void ActivateCollider()
    {
        Debug.Log("teste");
        HitCollider.SetActive(true);
    }

    public void DeactivateCollider()
    {
        Debug.Log("teste2");
        HitCollider.SetActive(false);
    }
    public void ChangeTextoCoin(){
        coinCounter+=1;
        coinText.text = coinCounter.ToString();
    }
    public void Die(){
        Destroy(gameObject);
        ReloadCurrentScene();

    }
    public void ReloadCurrentScene()
    {
    string currentSceneName = SceneManager.GetActiveScene().name;
    SceneManager.LoadSceneAsync(currentSceneName);
    }
    public void ApplyKnockback(Transform attacker)
{
    if (isBeingKnockedBack)
        return;
        
        isAttacking = false;

    if (HitCollider != null)
    HitCollider.SetActive(false);

    // Calcula a direção para longe do inimigo
    float direction = Mathf.Sign(
        transform.position.x - attacker.position.x
    );

    if (direction == 0)
        direction = 1f;

    // Interrompe o movimento normal
    isBeingKnockedBack = true;

    // Ativa a animação Hurt
    Anim.SetTrigger("Hurt");

    // Aplica o impulso
    rb.linearVelocity = new Vector2(
        direction * knockbackForce,
        knockbackUpForce
    );

    StartCoroutine(KnockbackRoutine());
}

private System.Collections.IEnumerator KnockbackRoutine()
{
    yield return new WaitForSeconds(knockbackDuration);

    isBeingKnockedBack = false;
}
public void EndAttack()
{
    isAttacking = false;
}
}