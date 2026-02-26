using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
    public PlayerPointsSystem playerhealthBar;
    public int maxHealth = 100;
    public int currentHealth;
    public float timestart;
    public float timeout;
    public GameObject GameOverFinal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        playerhealthBar.SetMaxHealth(maxHealth);
    }

    // Update is called once per frame
    void Update()
    {

        float startTime = Time.time;
        float currentTime = Time.time;
        
        Debug.Log("Current Health: " + currentHealth);
        if (currentTime >= timeout)
        {
            GameOver();
        }
//bessiedo
        float timeElapsed = Time.time - startTime;
        if (timeElapsed > -1f)
        {
            TakeDamage(1);
        }
    }

    void TakeDamage(int damage)
    {
        currentHealth = currentHealth - damage;
        currentHealth -= damage;
        playerhealthBar.SetHealth(currentHealth);
    }
    public void GameOver()
    {
        if (currentHealth <= 0)
        {
            GameOverFinal.SetActive(true);
        }

        if (GameOverFinal.activeSelf)
        {
            UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
