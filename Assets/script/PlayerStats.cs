using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PlayerStats : MonoBehaviour
{
    [Header("Здоровье")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Стамина")]
    public float maxStamina = 100f;
    private float currentStamina;

    [Header("Бег")]
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float staminaDrain = 20f;
    public float staminaRegen = 15f;
    public float regenDelay = 1f;

    [Header("Прыжок")]
    public float jumpStaminaCost = 10f;

    [Header("UI")]
    public Image healthFill;
    public Image staminaFill;

    [Header("UI Смерти")]
    public GameObject deathScreen;
    private bool isDead = false;

    [HideInInspector] public bool isRunning = false;
    [HideInInspector] public bool canRun = true;

    private float regenTimer = 0f;

    void Start()
    {
        currentHealth = maxHealth;
        currentStamina = maxStamina;
        UpdateUI();
        if (deathScreen != null) deathScreen.SetActive(false);
    }

    void Update()
    {
        if (isDead) return;
        HandleStamina();
        UpdateUI();
    }

    void HandleStamina()
    {
        var keyboard = Keyboard.current;
        bool wantsToRun = false;
        bool isMoving = false;

        if (keyboard != null)
        {
            // Проверка бега
            wantsToRun = (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed) && currentStamina > 0f;
            
            // Проверка движения (нажимает ли игрок WASD)
            isMoving = keyboard.wKey.isPressed || keyboard.sKey.isPressed || keyboard.aKey.isPressed || keyboard.dKey.isPressed;
        }

        isRunning = wantsToRun && isMoving && canRun;

        if (isRunning)
        {
            currentStamina -= staminaDrain * Time.deltaTime;
            currentStamina = Mathf.Max(currentStamina, 0f);
            regenTimer = regenDelay;
            
            if (currentStamina <= 0f) canRun = false;
        }
        else
        {
            if (regenTimer > 0f) 
            {
                regenTimer -= Time.deltaTime;
            }
            else
            {
                currentStamina += staminaRegen * Time.deltaTime;
                currentStamina = Mathf.Min(currentStamina, maxStamina);
                if (currentStamina >= maxStamina * 0.2f) canRun = true;
            }
        }
    }

    void UpdateUI()
    {
        if (healthFill != null) healthFill.fillAmount = currentHealth / maxHealth;
        if (staminaFill != null) staminaFill.fillAmount = currentStamina / maxStamina;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0f);
        UpdateUI();
        if (currentHealth <= 0f) Die();
    }

    public bool TrySpendStamina(float amount)
    {
        if (isDead) return false;
        
        if (currentStamina >= amount)
        {
            currentStamina -= amount;
            regenTimer = regenDelay;
            UpdateUI();
            return true;
        }
        return false;
    }

    void Die()
    {
        isDead = true;
        if (deathScreen != null) deathScreen.SetActive(true);
        if (AudioManager.instance != null) AudioManager.instance.PlayDeathMusic();
            
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            if (script != this) script.enabled = false;
        }
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        if (AudioManager.instance != null) AudioManager.instance.PlayBackgroundMusic();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}