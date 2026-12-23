using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int life = 5;
    [SerializeField] private int minLife, maxLife;
    [SerializeField] private float blinkTime;
    [SerializeField] private float redBlinkTime;
    [SerializeField] private float invincibilityDuration = 2f;

    public bool IsDead { get; private set; } = false;
    private bool isInvincible = false;

    // 1. Campos: existem enquanto o objeto existir
    private PlayerController controllerPlayer;
    private SpriteRenderer spriteR;
    private Animator animator;
    private PlayerAttack playerAttack;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Image[] hearts;

    // 2. Awake: busca os componentes uma única vez
    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
        controllerPlayer = GetComponent<PlayerController>();
        spriteR = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        UpdateHearts();
    }

    private void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < life)
            {
                hearts[i].color = Color.white;                   
            }
            else
            {
                hearts[i].color = new Color(1f, 1f, 1f, 0.25f);
            }
        }
    }
    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;

        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(redBlinkTime);

        if (gameManager == null || !gameManager.IsPaused)
        {
            Time.timeScale = 1f;
        }

        for (float i = 0; i < invincibilityDuration; i += blinkTime * 2)
        {
            spriteR.enabled = false;
            yield return new WaitForSeconds(blinkTime);
            spriteR.enabled = true;
            yield return new WaitForSeconds(blinkTime);
        }

        isInvincible = false;
    }

    private IEnumerator RedBlinkRoutine()
    {
        spriteR.color = Color.red;
        yield return new WaitForSecondsRealtime(redBlinkTime);
        spriteR.color = Color.white;
    }

    public void TakeDamage(int damage, Vector2 knockback)
    {
        if (IsDead || damage <= 0 || isInvincible || controllerPlayer.IsDashing)
        {
            return;
        }

        life = Mathf.Max(life - damage, minLife);
        StartCoroutine(RedBlinkRoutine());
        UpdateHearts();
        Debug.Log("Player recebeu um hit! Vida atual: " + life);

        if (life <= 0)
        {
            Die();
        }
        else
        {
            controllerPlayer.ApplyKnockback(knockback);
            StartCoroutine(InvincibilityRoutine());
        }
    }

    public bool HealPlayer(int heal)
    {

        if (IsDead || heal <= 0 || life >= maxLife)
        {
            return false; 
        }

        life = Mathf.Min(life + heal, maxLife);
        UpdateHearts();
        Debug.Log("Player curou " + heal + " de vida | Vida atual: " + life);
        return true;

    }

    public void Die()
    {
        if (IsDead)
        {
            return;
        }

        IsDead = true;
        Debug.Log("Player morreu!");

        if (controllerPlayer != null)
        {
            controllerPlayer.enabled = false;
        }

        if (spriteR != null)
        {
            spriteR.flipY = true;
        }
        if (animator != null)
        {
            animator.enabled = false;
        }
        if (playerAttack != null)
        {
            playerAttack.enabled = false;
        }
        if (gameManager != null)
        {
            gameManager.RestartGameAfterDead();
        }
        else
        {
            Debug.LogWarning("PlayerHealth: GameManager não foi atribuído no Inspector!");
        }
    }
}