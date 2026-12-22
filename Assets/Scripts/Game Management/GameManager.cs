using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float restartTime = 1f;
    [SerializeField] private GameObject victoryScreen;
    [SerializeField] private GameObject MenuScreen;
    [SerializeField] private GameObject pauseScreen;
    public bool IsPaused { get; private set; }
    public bool OnMenu { get; private set; }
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

    private void Menu()
    {
        if (MenuScreen != null)
        {
            OnMenu = true;
            MenuScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    private void Pause()
    {
        if (pauseScreen != null && !OnMenu) {

            if (!IsPaused)
            {
                IsPaused = true;
                Time.timeScale = 0f;
                pauseScreen.SetActive(true);
            }
            else
            {
                IsPaused = false;
                Time.timeScale = 1f;
                pauseScreen.SetActive(false);
            }
        }

    }

    private void Awake()
    {
        Time.timeScale = 1f;

        if (MenuScreen != null)
        {
            IsPaused = false;
            Menu();
        }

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

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            if (MenuScreen != null && !IsPaused)
            {
                MenuScreen.SetActive(false);
                Time.timeScale = 1f;
                OnMenu = false;
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseScreen != null)
            {
                Pause();
            }
        }
    }
}
