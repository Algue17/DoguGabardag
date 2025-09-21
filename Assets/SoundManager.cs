using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [Header("Sliders")]
    public Slider masterSlider;    // Tüm ses
    public Slider musicSlider;     // Sadece müzik

    [Header("Audio Sources")]
    public AudioSource musicAudio;    // Oyun müziði
    public AudioSource[] allAudio;    // Animasyon, UI ve diðer tüm sesler

    void Start()
    {
        if (masterSlider != null)
            masterSlider.onValueChanged.AddListener(SetMasterVolume);

        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
    }

    void SetMasterVolume(float value)
    {
        // Master volume tüm sesleri etkiler
        AudioListener.volume = value;

        // Eðer bazý sesleri ayrý kontrol etmek istersen hepsini buradan da ayarlayabilirsin
        foreach (AudioSource a in allAudio)
        {
            if (a != null)
                a.volume = value;
        }
    }

    void SetMusicVolume(float value)
    {
        if (musicAudio != null)
            musicAudio.volume = value;   // Sadece müzik
    }
}