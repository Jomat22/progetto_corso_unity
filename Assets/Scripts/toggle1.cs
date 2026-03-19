using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class toggle1 : MonoBehaviour
{

    public GameObject targetObject; 

    public TextMeshProUGUI statusText; 
    public string activeMsg = "Stato: Attivo";
    public string inactiveMsg = "Stato: Disattivo";

    public void ToggleTarget(bool isOn)
    {
        if (targetObject != null)
            targetObject.SetActive(isOn);

        if (statusText != null)
            statusText.text = isOn ? activeMsg : inactiveMsg;
    }
}