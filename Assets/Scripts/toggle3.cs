using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class toggle3 : MonoBehaviour
{
    public GameObject imageObj;
    public GameObject textObj;
    public GameObject buttonObj;

    public TextMeshProUGUI summaryText;

    public void UpdateStatus()
    {
        List<string> visibleItems = new List<string>();

        if (imageObj.activeSelf) visibleItems.Add("Immagine");
        if (textObj.activeSelf) visibleItems.Add("Testo");
        if (buttonObj.activeSelf) visibleItems.Add("Pulsante");

        if (visibleItems.Count > 0)
            summaryText.text = "Elementi visibili: " + string.Join(", ", visibleItems);
        else
            summaryText.text = "Tutto nascosto";
    }

    public void ToggleImage(bool val) { imageObj.SetActive(val); UpdateStatus(); }
    public void ToggleText(bool val) { textObj.SetActive(val); UpdateStatus(); }
    public void ToggleButton(bool val) { buttonObj.SetActive(val); UpdateStatus(); }
}