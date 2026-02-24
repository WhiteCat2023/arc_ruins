using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MapSelectionCanvasUI : MonoBehaviour
{
    public AudioMixer audioMixer;

    public Slider musicSlider;
    public Slider sfxSlider;

    public void BackToMenu()
    {
        LevelManager.Instance.LoadScene("Menu", "CrossFade");
        MusicManager.Instance.PlayMusic("Menu");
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
