using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

public class OptionsMenu : MonoBehaviour
{
    [Header("Vídeo")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Toggle fullscreenToggle;

    [Header("Áudio")]
    [SerializeField] private AudioMixer audioMixer;      // Mixer com o parâmetro "MasterVolume"
    [SerializeField] private Slider volumeSlider;

    private Resolution[] _resolutions;
    private const string PREF_RES_INDEX = "resolutionIndex";
    private const string PREF_FULLSCREEN = "fullscreen";
    private const string PREF_VOLUME = "masterVolume";

    private void Start()
    {
        SetupResolutions();
        SetupFullscreen();
        SetupVolume();
    }

    // ---------- RESOLUÇÃO ----------

    private void SetupResolutions()
    {
        if (resolutionDropdown == null)
        {
            Debug.LogWarning("OptionsMenu: resolutionDropdown não atribuído.");
            return;
        }

        _resolutions = Screen.resolutions;

        resolutionDropdown.ClearOptions();

        int currentResolutionIndex = 0;
        var options = new System.Collections.Generic.List<string>();

        for (int i = 0; i < _resolutions.Length; i++)
        {
            string option = $"{_resolutions[i].width} x {_resolutions[i].height} @{_resolutions[i].refreshRateRatio.numerator / (float)_resolutions[i].refreshRateRatio.denominator:F0}Hz";
            options.Add(option);

            if (_resolutions[i].width == Screen.currentResolution.width &&
                _resolutions[i].height == Screen.currentResolution.height &&
                _resolutions[i].refreshRateRatio.numerator == Screen.currentResolution.refreshRateRatio.numerator &&
                _resolutions[i].refreshRateRatio.denominator == Screen.currentResolution.refreshRateRatio.denominator)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);

        // Carrega resolução salva (se houver)
        int savedIndex = PlayerPrefs.GetInt(PREF_RES_INDEX, currentResolutionIndex);
        savedIndex = Mathf.Clamp(savedIndex, 0, _resolutions.Length - 1);

        resolutionDropdown.value = savedIndex;
        resolutionDropdown.RefreshShownValue();

        ApplyResolution(savedIndex);
    }

    public void OnResolutionChanged(int index)
    {
        ApplyResolution(index);
        PlayerPrefs.SetInt(PREF_RES_INDEX, index);
        PlayerPrefs.Save();
    }

    private void ApplyResolution(int index)
    {
        if (_resolutions == null || _resolutions.Length == 0) return;

        Resolution res = _resolutions[index];
        FullScreenMode mode = Screen.fullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Screen.SetResolution(res.width, res.height, mode, res.refreshRateRatio);
    }

    // ---------- FULLSCREEN ----------

    private void SetupFullscreen()
    {
        bool defaultFullscreen = Screen.fullScreen;
        bool isFullscreen = PlayerPrefs.GetInt(PREF_FULLSCREEN, defaultFullscreen ? 1 : 0) == 1;

        Screen.fullScreen = isFullscreen;

        if (fullscreenToggle != null)
            fullscreenToggle.isOn = isFullscreen;
    }

    public void OnFullscreenToggleChanged(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt(PREF_FULLSCREEN, isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    // ---------- ÁUDIO ----------

    private void SetupVolume()
    {
        if (audioMixer == null)
        {
            Debug.LogWarning("OptionsMenu: audioMixer não atribuído.");
            return;
        }

        float defaultVolume = 0.8f;
        float savedVolume = PlayerPrefs.GetFloat(PREF_VOLUME, defaultVolume);
        savedVolume = Mathf.Clamp01(savedVolume);

        if (volumeSlider != null)
            volumeSlider.value = savedVolume;

        ApplyVolume(savedVolume);
    }

    public void OnVolumeSliderChanged(float value)
    {
        ApplyVolume(value);
        PlayerPrefs.SetFloat(PREF_VOLUME, value);
        PlayerPrefs.Save();
    }

    private void ApplyVolume(float value01)
    {
        if (audioMixer == null) return;

        float dB;
        if (value01 <= 0.0001f)
            dB = -80f;
        else
            dB = Mathf.Lerp(-30f, 0f, value01); 

        audioMixer.SetFloat("MasterVolume", dB);
    }

    // ---------- ABRIR / FECHAR PAINEL (opcional) ----------

    public void OpenPanel()
    {
        gameObject.SetActive(true);
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);
    }
}
