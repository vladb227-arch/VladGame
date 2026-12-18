using UnityEngine;

public class PlayerModel : MonoBehaviour
{
    public float MaxHealth { get; private set; } = 100f;
    public float CurrentHealth { get; private set; }
    
    public float MaxStamina { get; private set; } = 100f;
    public float CurrentStamina { get; private set; }
    
    public bool IsRunning { get; private set; } = false;
    
    public float WalkSpeed { get; private set; } = 5f;
    public float RunSpeed { get; private set; } = 9f;
    public float JumpStaminaCost { get; private set; } = 10f;
    
    private float staminaDrain = 20f;
    private float staminaRegen = 15f;
    private float regenTimer = 0f;

    public void Initialize()
    {
        CurrentHealth = MaxHealth;
        CurrentStamina = MaxStamina;
    }

    public void UpdateStamina(float deltaTime, bool wantsToRun, bool isMoving)
    {
        IsRunning = wantsToRun && isMoving && CurrentStamina > 0f;

        if (IsRunning)
        {
            CurrentStamina -= staminaDrain * deltaTime;
            CurrentStamina = Mathf.Max(CurrentStamina, 0f);
            regenTimer = 1f;
        }
        else
        {
            if (regenTimer > 0f) regenTimer -= deltaTime;
            else
            {
                CurrentStamina += staminaRegen * deltaTime;
                CurrentStamina = Mathf.Min(CurrentStamina, MaxStamina);
            }
        }
    }

    public void TakeDamage(float amount)
    {
        CurrentHealth -= amount;
        CurrentHealth = Mathf.Max(CurrentHealth, 0f);
    }

    public bool TrySpendStamina(float amount)
    {
        if (CurrentStamina >= amount)
        {
            CurrentStamina -= amount;
            regenTimer = 1f;
            return true;
        }
        return false;
    }
}