using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class GameMenu : MonoBehaviour
{

    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject settings;
    public AudioMixer audioMixer;

    public Slider musicSlider;
    public Slider sfxSlider;

    private void Start()
    {
        LoadVolume();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
        LoadVolume();
    }


    public void ToggleMenu()
    {
        optionsMenu.SetActive(!optionsMenu.activeSelf);
            menu.SetActive(!menu.activeSelf);
            settings.SetActive(!settings.activeSelf);
    }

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
