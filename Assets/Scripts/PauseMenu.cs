using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Slider volumeSlider;

    public GameObject pauseMenu;
    public GameObject optionsMenu;
    public GameObject audioMenu;

    void Start()
    {
        pauseMenu.SetActive(false);
        optionsMenu.SetActive(false);
        audioMenu.SetActive(false);
        if(audioSource == null)
        {
            GameObject audioSourceObject = GameObject.FindWithTag("Music");
            if(audioSourceObject != null)
            {
                audioSource = audioSourceObject.GetComponent<AudioSource>();
            }
            else
            {
                audioSource = FindObjectOfType<AudioSource>();
            }
        }
        volumeSlider.value = audioSource.volume;
    }

    public void RestartGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ChangeVolume()
    {
        audioSource.volume = volumeSlider.value;
    }

    public void OpenMenu(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if(pauseMenu.activeSelf)
            {
                pauseMenu.SetActive(false);
            }
            else
            {
                pauseMenu.SetActive(true);
            }
        }
    }
}
