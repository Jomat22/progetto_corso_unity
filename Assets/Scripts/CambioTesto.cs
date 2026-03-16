using UnityEngine;
using TMPro; 

public class CambioTesto : MonoBehaviour
{
    public TextMeshProUGUI testoBottone;

    public void CambiaStato()
    {
        if (testoBottone.text == "SPENTO")
        {
            testoBottone.text = "ACCESO";
            testoBottone.color = Color.green;
        }
        else
        {
            testoBottone.text = "SPENTO";
            testoBottone.color = Color.red;
        }
    }
}