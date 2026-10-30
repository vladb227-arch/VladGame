using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance; // Чтобы враги могли легко его найти

    [Header("UI Победы")]
    public GameObject victoryScreen;
    
    private int enemiesRemaining;
    private bool isGameOver = false;

    void Awake()
    {
        // Настраиваем синглтон
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Считаем всех врагов на сцене при старте (у них должен быть тег "Enemy")
        enemiesRemaining = GameObject.FindGameObjectsWithTag("Enemy").Length;
        
        // Скрываем экран победы при старте
        if (victoryScreen != null) 
            victoryScreen.SetActive(false);
    }

    // Этот метод вызывает враг, когда умирает
    public void EnemyKilled()
    {
        if (isGameOver) return;

        enemiesRemaining--;
        Debug.Log("Врагов осталось: " + enemiesRemaining);

        if (enemiesRemaining <= 0)
        {
            TriggerVictory();
        }
    }

    void TriggerVictory()
    {
        isGameOver = true;
        
        // Показываем экран
        if (victoryScreen != null) 
            victoryScreen.SetActive(true);

        // Включаем победную музыку
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayVictoryMusic();
        }

        // Освобождаем курсор, чтобы можно было нажать кнопку
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Отключаем управление игроком
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            MonoBehaviour[] scripts = player.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in scripts)
            {
                if (script != this) script.enabled = false;
            }
        }
    }

    // Этот метод мы привяжем к кнопке "Заново"
    public void RestartGame()
    {
        // Возвращаем фоновую музыку
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayBackgroundMusic();
        }

        // Перезагружаем текущую сцену
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}