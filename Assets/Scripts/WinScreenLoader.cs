using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class WinScreenLoader : MonoBehaviour
{
    public Transform respawnPoint;   
    public Rigidbody2D playerRb;
    public CharacterMove characterMove; 
    public HealthDisplay healthDisplay;
    public GameObject winScreen;
    
    public void Start()
    {
        winScreen.SetActive(false);
    }
    
    public void ReloadLevel()
    {
        SceneManager.LoadSceneAsync(1);
    }
    public void Respawn()
    {
        winScreen.SetActive(false);
        playerRb.position = respawnPoint.position;
        characterMove.enabled = true;
        healthDisplay.currentHealth = healthDisplay.maxHealth;
        healthDisplay.UpdateHearts();
    }                         
}
