using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class HealthManager : MonoBehaviour 
{
    public Image HealthBar;
    public float HealthAmount = 100;

    void Start()
    {

    }

    void Update()
    {
        if (HealthAmount <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            TakeDamage(20);
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Heal(5);
        }
    }  

    public void TakeDamage(float damage)
    {
        HealthAmount -= damage;
        HealthBar.fillAmount = HealthAmount / 100;
    }

    public void Heal(float healingAmount)
    {
        HealthAmount += healingAmount;
        HealthAmount = Mathf.Clamp(HealthAmount, 0, 100);

        HealthBar.fillAmount = HealthAmount / 100;
    }
}

