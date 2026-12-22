using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{

    [SerializeField] private float redBlinkTime;
    [SerializeField] private int life = 5;
    [SerializeField] private float timeToDestroy = 1f;
    public bool IsDead { get; private set; } = false;
    private BoxCollider2D enemyCollider;
    private Rigidbody2D enemyRb;
    private EnemyController controllerEnemy;
    private EnemyAttack attackEnemy;
    private SpriteRenderer spriteR;
    private GameManager gameManager;
    

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        enemyCollider = GetComponent<BoxCollider2D>();
        enemyRb = GetComponent<Rigidbody2D>();
        attackEnemy = GetComponent<EnemyAttack>();
        controllerEnemy = GetComponent<EnemyController>();
        spriteR = GetComponent<SpriteRenderer>();

        if (gameManager != null)
        {
            gameManager.RegisterEnemy();
        }
    }

    private IEnumerator RedBlinkRoutine()
    {
        spriteR.color = Color.red;
        yield return new WaitForSecondsRealtime(redBlinkTime);
        spriteR.color = Color.white;
    }

    public void TakeDamage(int damage, Vector2 knockback)
    {


        life -= damage;

        attackEnemy.CancelAttack();
        StartCoroutine(RedBlinkRoutine());

        life = Mathf.Max(life, 0);

        Debug.Log("Inimigo recebeu dano! Vida: " + life);

        if (life <= 0)
        {
            Die();
        }
        else
        {
            controllerEnemy.ApplyKnockback(knockback);
        }
    }

    private IEnumerator DeathRoutine()
    {
        if (spriteR != null)
        {
            spriteR.flipY = true;
        }

        yield return new WaitForSeconds(timeToDestroy);
        Destroy(gameObject);
    }

    private void Die()
    {
        if (IsDead)
        {
            return;
        }

        Debug.Log("Inimigo morreu!");

        IsDead = true;

        if (gameManager != null)
        {
            gameManager.EnemyDied();
        }

        if (enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        if (controllerEnemy != null)
        {
            controllerEnemy.enabled = false;
        }

        if (attackEnemy != null)
        {
            attackEnemy.enabled = false;
        }

        if (enemyRb != null)
        {
            enemyRb.linearVelocity = Vector2.zero;
        }

        StartCoroutine(DeathRoutine());
    }
}