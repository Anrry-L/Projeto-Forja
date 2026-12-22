using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float restartTime = 1f;
    [SerializeField] private GameObject victoryScreen;
    private int enemiesAlive;

    private IEnumerator RestartDeadRoutine()
    {
        yield return new WaitForSeconds(restartTime);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void RegisterEnemy()
    {
        enemiesAlive += 1;
    }

    public void EnemyDied()
    {
        enemiesAlive -= 1;
        if (enemiesAlive <= 0)
        {
            Victory();
        }
    }

    private void Victory()
    {
        Debug.Log("Você ganhou!");
        if (victoryScreen != null)
        {
            victoryScreen.SetActive(true);
        }
    }

    private void Awake()
    {
        Time.timeScale = 1f;

        if (victoryScreen != null)
        {
            victoryScreen.SetActive(false);
        }
    }

    public void RestartGameAfterDead()
    {
        StartCoroutine(RestartDeadRoutine());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
