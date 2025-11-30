using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Slider volumeSlider;

    private void Awake()
    {
        DontDestroyOnLoad(audioSource.gameObject);
    }

    void Start()
    {
        audioSource.volume = 0.5f;
        volumeSlider.value = 0.5f;
    }
    public void StartGame()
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


}
