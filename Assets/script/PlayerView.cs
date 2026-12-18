using UnityEngine;
using UnityEngine.UI;

public class PlayerView : MonoBehaviour
{
    [Header("Ссылки на UI")]
    public Image healthFill;
    public Image staminaFill;
    public GameObject deathScreen;

    public void UpdateUI(float currentHP, float maxHP, float currentStamina, float maxStamina)
    {
        if (healthFill != null) 
            healthFill.fillAmount = currentHP / maxHP;
            
        if (staminaFill != null) 
            staminaFill.fillAmount = currentStamina / maxStamina;
    }

    public void ShowDeathScreen()
    {
        if (deathScreen != null) deathScreen.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}