using UnityEngine;
using TMPro; 

public class GestoreDifficolta : MonoBehaviour
{
    public TextMeshProUGUI testoFeedback; 

    public void MostraMessaggio(int indice)
    {
        switch (indice)
        {
            case 0:
                testoFeedback.text = "Modalità Facile";
                testoFeedback.color = Color.green;
                break;
            case 1:
                testoFeedback.text = "Modalità Medio";
                testoFeedback.color = Color.yellow;
                break;
            case 2:
                testoFeedback.text = "Modalità Difficile";
                testoFeedback.color = Color.red;
                break;
            default:
                testoFeedback.text = "";
                break;
        }
    }
}