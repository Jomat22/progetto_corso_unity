using UnityEngine;
using UnityEngine.UI;

public class LightController : MonoBehaviour
{
    public Light mainLight;       
    public Slider intensitySlider; 

    void Start()
    {
        if (mainLight != null && intensitySlider != null)
        {
            intensitySlider.value = mainLight.intensity;
            intensitySlider.onValueChanged.AddListener(ChangeIntensity);
        }
    }

    public void ChangeIntensity(float value)
    {
        if (mainLight != null)
        {
            mainLight.intensity = value;
        }
    }
}