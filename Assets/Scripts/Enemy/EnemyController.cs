using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float knockbackDuration = 0.2f;
    [SerializeField] private Transform player;
    private PlayerHealth playerHealth;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float stopDistance = 0.9f;
    [SerializeField] private float stunnedDuration = 0.5f;
    private Collider2D playerCollider;
    private Rigidbody2D enemyRb;
    private Vector2 moveDirection;
    public Vector2 FacingDirection { get; private set; } = Vector2.down;
    private Vector2 lastSeenPosition;
    private Coroutine knockbackRoutine;
    private bool hasLastSeenPosition = false;
    public bool IsStunned { get; private set; } = false;
    public bool IsKnockedBack { get; private set; } = false;
    public bool CanMove { get; set; } = true;

    private IEnumerator KnockbackRoutine(Vector2 knockback)
    {
        IsKnockedBack = true;
        IsStunned = true;

        for (float timer = 0f; timer < knockbackDuration; timer += Time.fixedDeltaTime)
        {
            float progress = timer / knockbackDuration;
            enemyRb.linearVelocity = Vector2.Lerp(knockback, Vector2.zero, progress);
            yield return new WaitForFixedUpdate();
        }

        IsKnockedBack = false;                 // acabou o empurrão...
        yield return new WaitForSeconds(stunnedDuration);
        IsStunned = false;                     // ...e agora o stun
    }

    public void ApplyKnockback(Vector2 knockback)
    {
        if (knockbackRoutine != null)
        {
            StopCoroutine(knockbackRoutine);   // golpe novo reinicia o stun
        }

        knockbackRoutine = StartCoroutine(KnockbackRoutine(knockback));
    }

    private void Awake()
    {
        enemyRb = GetComponent<Rigidbody2D>();

        if (player == null)
        {
            GameObject playerObject = GameObject.FindWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
        if (player != null)
        {
            playerCollider = player.GetComponent<Collider2D>();
            playerHealth = player.GetComponent<PlayerHealth>();
        }
    }

    private void Start()
    {
        if (player == null)
        {
            Debug.LogWarning("EnemyController: Player não foi atribuído no Inspector!");
        }
    }

    private void FixedUpdate()
    {

        if (IsKnockedBack)
        {
            return;
        }

        if (player == null || playerHealth == null || !CanMove || IsStunned || playerHealth.IsDead)
        {
            enemyRb.linearVelocity = Vector2.zero;
            return;
        }

        if (player == null || playerHealth == null || !CanMove || playerHealth.IsDead)
        {
            enemyRb.linearVelocity = Vector2.zero;
            return;
        }
        if (IsKnockedBack)
        {
            return;
        }


        if (CanSeePlayer())
        {
            lastSeenPosition = player.position;
            hasLastSeenPosition = true;

            Vector2 toPlayer = (Vector2)playerCollider.bounds.center - enemyRb.position;

            if (toPlayer.magnitude <= stopDistance)
            {
                enemyRb.linearVelocity = Vector2.zero;
                FacingDirection = toPlayer.normalized;
                return;
            }
        }

        if (!hasLastSeenPosition)
        {
            enemyRb.linearVelocity = Vector2.zero;
            return;
        }

        if (Vector2.Distance(enemyRb.position, lastSeenPosition) < 0.1f)
        {
            hasLastSeenPosition = false;
            enemyRb.linearVelocity = Vector2.zero;
            return;
        }

        moveDirection = (lastSeenPosition - enemyRb.position).normalized;
        enemyRb.linearVelocity = moveDirection * moveSpeed;

        if (moveDirection != Vector2.zero)
        {
            FacingDirection = moveDirection;
        }
    }

    private bool CanSeePlayer()
    {
        RaycastHit2D linhaVisao = Physics2D.Linecast(transform.position, player.transform.position, wallLayer);
        Debug.DrawLine(transform.position, player.position, Color.red);
        return linhaVisao.collider == null;
    }
}