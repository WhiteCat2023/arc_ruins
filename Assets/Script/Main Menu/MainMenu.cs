using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public AudioMixer audioMixer;

    public Slider musicSlider;
    public Slider sfxSlider;
    private void Start()
    {
        LoadVolume();
        MusicManager.Instance.PlayMusic("Menu");
    }
    public void Play()
    {
        LevelManager.Instance.LoadScene("Map_Selection", "CrossFade");
        //SceneManager.LoadScene("Game");
        MusicManager.Instance.PlayMusic("Menu");
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void UpdateMusicVolume(float volume)
    {
        audioMixer.SetFloat("Music", volume);
    }

    public void UpdateSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFX", volume);
    }

    public void SaveVolume()
    {
        audioMixer.GetFloat("Music", out float musicVolume);
        audioMixer.GetFloat("SFX", out float sfxVolume);
        PlayerPrefs.SetFloat("Music", musicVolume);
        PlayerPrefs.SetFloat("SFX", sfxVolume);

    }

    public void LoadVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("Music");
        sfxSlider.value = PlayerPrefs.GetFloat("SFX");

    }
}
