using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D playerRb;
    public float moveSpeed = 5f;
    public float runMultiplier = 1.8f;
    [SerializeField] private float knockbackDuration = 0.2f;
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 0.8f;
    private bool isKnockedBack = false;
    public bool IsDashing { get; private set; } = false;
    private bool canDash = true;
    private Vector2 movementDirection;
    public Vector2 FacingDirection { get; private set; } = Vector2.down;

    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        movementDirection = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;

        if (movementDirection != Vector2.zero)
        {
            FacingDirection = movementDirection;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash && !isKnockedBack)
        {
            StartCoroutine(DashingRoutine());
        }
    }

    void FixedUpdate()
    {
        if (isKnockedBack || IsDashing)
        {
            return;
        }

        playerRb.linearVelocity = movementDirection * moveSpeed;
    }

    public void ApplyKnockback(Vector2 knockback)
    {
        StartCoroutine(KnockbackRoutine(knockback));
    }

    private IEnumerator DashingRoutine()
    {
        canDash = false;
        IsDashing = true;
        playerRb.linearVelocity = FacingDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);
        IsDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private IEnumerator KnockbackRoutine(Vector2 knockback)
    {
        isKnockedBack = true;

        for (float timer = 0f; timer < knockbackDuration; timer += Time.fixedDeltaTime)
        {
            float progress = timer / knockbackDuration;
            playerRb.linearVelocity = Vector2.Lerp(knockback, Vector2.zero, progress);
            yield return new WaitForFixedUpdate();
        }

        playerRb.linearVelocity = Vector2.zero;
        isKnockedBack = false;
    }

    private void OnDisable()
    {
        movementDirection = Vector2.zero;
        playerRb.linearVelocity = Vector2.zero;
    }
}