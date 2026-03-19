using UnityEngine;
using UnityEngine.UI; 
using TMPro;           

public class GestoreDropdown : MonoBehaviour
{
    public TMP_Dropdown mioDropdown;
    public Image pannelloSfondo;   

    public void CambiaColore(int indice)
    {
        switch (indice)
        {
            case 0: 
                pannelloSfondo.color = Color.red;
                break;
            case 1: 
                pannelloSfondo.color = Color.green;
                break;
            case 2: 
                pannelloSfondo.color = Color.blue;
                break;
        }
    }
}