using UnityEngine;
using UnityEngine.Audio;

public class AudioMixerManager : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private GameObject[] masterSlider;
    [SerializeField] private GameObject[] musicSlider;
    [SerializeField] private GameObject[] soundSlider;

    private int _masterSliderCounter;
    private int _musicSliderCounter;
    private int _soundSliderCounter;

    private void Start()
    {
        _masterSliderCounter = 7;
        _musicSliderCounter = 7;
        _soundSliderCounter = 7;
    }
    
    public void AddMasterVolume()
    {
        if (_masterSliderCounter < 9)
        {
            float currentVolume = 0;
            mixer.GetFloat("MasterVolume", out currentVolume);
            mixer.SetFloat("MasterVolume", currentVolume + 10f); 
            _masterSliderCounter++;
            masterSlider[_masterSliderCounter].SetActive(true);
        }
    }

    public void DecreaseMasterVolume()
    {
        if (_masterSliderCounter > 0)
        {
            float currentVolume = 0;
            mixer.GetFloat("MasterVolume", out currentVolume);
            mixer.SetFloat("MasterVolume", currentVolume - 10f); 
            masterSlider[_masterSliderCounter].SetActive(false); 
            _masterSliderCounter--;
            
        }
    }

    public void AddMusicVolume()
    {
        if (_musicSliderCounter < 9)
        {
            float currentVolume = 0;
            mixer.GetFloat("MusicVolume", out currentVolume);
            mixer.SetFloat("MusicVolume", currentVolume + 10f); 
            _musicSliderCounter++;
            musicSlider[_musicSliderCounter].SetActive(true);
        }
    }

    public void DecreaseMusicVolume()
    {
        if (_musicSliderCounter > 0)
        {
            float currentVolume = 0;
            mixer.GetFloat("MusicVolume", out currentVolume);
            mixer.SetFloat("MusicVolume", currentVolume - 10f); 
            musicSlider[_musicSliderCounter].SetActive(false); 
            _musicSliderCounter--;
        }
    }

    public void AddSFXVolume()
    {
        if (_soundSliderCounter < 9)
        {
            float currentVolume = 0;
            mixer.GetFloat("SFXVolume", out currentVolume);
            mixer.SetFloat("SFXVolume", currentVolume + 10f); 
            _soundSliderCounter++;
            soundSlider[_soundSliderCounter].SetActive(true);
        }
    }

    public void DecreaseSFXVolume()
    {
        if (_soundSliderCounter > 0)
        {
            float currentVolume = 0;
            mixer.GetFloat("SFXVolume", out currentVolume);
            mixer.SetFloat("SFXVolume", currentVolume - 10f); 
            soundSlider[_soundSliderCounter].SetActive(false); 
            _soundSliderCounter--;
        };
    }
}
