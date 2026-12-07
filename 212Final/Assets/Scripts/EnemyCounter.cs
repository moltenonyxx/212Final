using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyCounter : MonoBehaviour
{
    public int enemiesSpawned = 0;
    public int enemiesAlive = 0;
    [SerializeField] TMP_Text waveCompleteText;
    EnemySpawner enemySpawner;
    MainMenu mainMenu;
    bool levelEnding = false;
    void Start()
    {
        waveCompleteText.enabled = false;
        enemySpawner = FindFirstObjectByType<EnemySpawner>();
        mainMenu = FindFirstObjectByType<MainMenu>();
        
    }
    void Update()
    {
        EndLevelCheck();
    }
    public void EnemySpawned()
    {
        enemiesSpawned++;
        enemiesAlive++;
    }

    public void EnemyDestroyed()
    {
        enemiesAlive--;

        if (enemiesAlive < 0)
        {
            enemiesAlive = 0;
        }
        Debug.Log("Enemies Alive: " + enemiesAlive);
    }

    public void EndLevelCheck()
    {
        if (!levelEnding && !enemySpawner.isLooping && enemiesAlive == 0)
        {
            Debug.Log("LEVEL COMPLETE - Loading next scene");

            levelEnding = true;
            StartCoroutine(ShowWaveComplete());
        }
    }

    IEnumerator ShowWaveComplete()
    {
        waveCompleteText.enabled = true;
        yield return new WaitForSeconds(3f);
        waveCompleteText.enabled = false;
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int lastScene = SceneManager.sceneCountInBuildSettings - 1;
        if (currentScene < lastScene)
        {
            SceneManager.LoadScene(currentScene + 1);
        }
        else
        {
            Application.Quit();
        }
    }
}