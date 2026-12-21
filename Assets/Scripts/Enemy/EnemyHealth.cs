using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{

    [SerializeField] private float redBlinkTime;
    [SerializeField] private int life = 5;
    private EnemyController controllerEnemy;
    private EnemyAttack attackEnemy;
    private SpriteRenderer spriteR;

    private void Awake()
    {
        attackEnemy = GetComponent<EnemyAttack>();
        controllerEnemy = GetComponent<EnemyController>();
        spriteR = GetComponent<SpriteRenderer>();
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



    private void Die()
    {
        Debug.Log("Inimigo morreu!");

        Destroy(gameObject);
    }
}