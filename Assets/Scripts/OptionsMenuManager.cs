using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OptionsMenuManager : MonoBehaviour
{
    public Toggle windowedToggle;
    public Slider musicVolumeSlider;
    public Button saveButton;
    public Button backButton;
    public GameObject unsavedChangesPanel;

    private bool settingsChanged = false;

    private void Start()
    {
        windowedToggle.isOn = PlayerPrefs.GetInt("WindowedMode", 1) == 1;
        musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        MusicManager.Instance.SetVolume(musicVolumeSlider.value);

        windowedToggle.onValueChanged.AddListener(OnWindowedToggleChanged);
        musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        saveButton.onClick.AddListener(SaveSettings);
        backButton.onClick.AddListener(AttemptToLeave);

        unsavedChangesPanel.SetActive(false);
    }

    private void OnWindowedToggleChanged(bool isWindowed)
    {
        settingsChanged = true;
        Screen.fullScreen = !isWindowed;
    }

    private void OnMusicVolumeChanged(float volume)
    {
        settingsChanged = true;
        MusicManager.Instance.SetVolume(volume);
    }

    private void SaveSettings()
    {
        settingsChanged = false;
        PlayerPrefs.SetInt("WindowedMode", windowedToggle.isOn ? 1 : 0);
        PlayerPrefs.SetFloat("MusicVolume", musicVolumeSlider.value);
        PlayerPrefs.Save();
    }

    private void AttemptToLeave()
    {
        if (settingsChanged)
        {
            unsavedChangesPanel.SetActive(true);
        }
        else
        {
            BackToMainMenu();
        }
    }

    private void HideWarning()
    {
        unsavedChangesPanel.SetActive(false);
    }

    private void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
