using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class VolumeController : MonoBehaviour
{
    public Slider volumeSlider;       
    public TextMeshProUGUI valueText;  

    void Start()
    {
        if (volumeSlider != null && valueText != null)
        {
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(UpdateVolume);
            UpdateVolume(volumeSlider.value);
        }
        else
        {
            Debug.LogError("I riferimenti non sono stati trovati");
        }
    }

    public void UpdateVolume(float value)
    {
        AudioListener.volume = value;
        if (valueText != null)
        {
            valueText.text = "Volume: " + (value * 100).ToString("F0") + "%";
        }
    }
}