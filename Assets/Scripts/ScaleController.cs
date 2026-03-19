using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScaleController : MonoBehaviour
{
    public GameObject targetObject;    
    public Slider scaleSlider;         
    public TextMeshProUGUI scaleText;  
    
    private bool isSliderEnabled = true;

    void Start()
    {
        scaleSlider.value = targetObject.transform.localScale.x;
        
        scaleSlider.onValueChanged.AddListener(UpdateScale);
        
        UpdateText(scaleSlider.value);
    }


    public void UpdateScale(float value)
    {
        if (isSliderEnabled)
        {
            targetObject.transform.localScale = new Vector3(value, value, value);
            UpdateText(value);
        }
    }

    // 2. Metodo per il Pulsante "Attiva/Disattiva"
    // Ogni volta che lo premi, inverte lo stato dello slider
    public void AttDis()
    {
        isSliderEnabled = !isSliderEnabled;
        
        scaleSlider.interactable = isSliderEnabled;
        
        Debug.Log("Slider attivo: " + isSliderEnabled);
    }

    // 3. Metodo per il Pulsante "Reset"
    public void Reset()
    {
        float defaultScale = 1f;
        targetObject.transform.localScale = Vector3.one;
        scaleSlider.value = defaultScale; 
        UpdateText(defaultScale);
    }

    void UpdateText(float value)
    {
        scaleText.text = "Scala Corrente: " + value.ToString("F2");
    }
}