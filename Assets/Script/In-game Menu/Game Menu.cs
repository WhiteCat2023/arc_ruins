using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class GameMenu : MonoBehaviour
{
    [SerializeField] private GameObject screenWidgets;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject settings;
    public AudioMixer audioMixer;

    public Slider musicSlider;
    public Slider sfxSlider;


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }

    }


    public void ToggleMenu()
    {
        //screenWidgets.SetActive(!screenWidgets.activeSelf);
        //optionsMenu.SetActive(!optionsMenu.activeSelf);
        //menu.SetActive(!menu.activeSelf);
        //settings.SetActive(!settings.activeSelf);

        bool opening = !optionsMenu.activeSelf;
        screenWidgets.SetActive(!opening);
        optionsMenu.SetActive(opening);


        if (opening)
        {
            menu.SetActive(true);
            settings.SetActive(false);
        }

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
        CloseSettings();

    }

    public void LoadVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("Music");
        sfxSlider.value = PlayerPrefs.GetFloat("SFX");

    }

    public void OpenSettings()
    {
        menu.SetActive(false);
        settings.SetActive(true);
    }

    public void CloseSettings()
    {
        menu.SetActive(true);
        settings.SetActive(false);
    }
}
