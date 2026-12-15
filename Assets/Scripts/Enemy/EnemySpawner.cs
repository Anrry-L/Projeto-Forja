using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform playerPosition;
    [SerializeField] private int enemyCount = 3;

    [SerializeField] private Vector2 areaMin = new Vector2(-10f, -7f);
    [SerializeField] private Vector2 areaMax = new Vector2(10f, 10f);

    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float wallCheckRadius = 0.7f;
    [SerializeField] private float enemyCheckRadius = 0.9f;
    [SerializeField] private float minPlayerDistance = 3f;
    [SerializeField] private int maxAttempts = 30;

    private void Start()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector2 position = new Vector2(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(areaMin.y, areaMax.y)
            );

            if (IsValidSpawn(position))
            {
                Instantiate(enemyPrefab, new Vector3(position.x, position.y, -6f), Quaternion.identity);
                return;
            }
        }

        Debug.LogWarning("EnemySpawner: não achou lugar livre depois de " + maxAttempts + " tentativas.");
    }

    private bool IsValidSpawn(Vector2 position)
    {
        if (Physics2D.OverlapCircle(position, wallCheckRadius, wallLayer) != null || Physics2D.OverlapCircle(position, enemyCheckRadius, enemyLayer) != null)
        {
            return false;
        }

        if (playerPosition != null && Vector2.Distance(position, (Vector2)playerPosition.position) < minPlayerDistance)
        {
            return false;
        }

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector2 center = (areaMin + areaMax) / 2f;
        Vector2 size = areaMax - areaMin;
        Gizmos.DrawWireCube(center, size);
    }
}