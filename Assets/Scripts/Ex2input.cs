using UnityEngine;
using TMPro;

public class Ex2input : MonoBehaviour
{
    public TMP_InputField inputFieldNumero;
    public TextMeshProUGUI testo;

    public void VerificaNumero(string valoreInserito)
    {
        if (string.IsNullOrEmpty(valoreInserito)) return;

        if (int.TryParse(valoreInserito, out int numero))
        {
            if (numero > 100)
            {
                testo.text = "Il numero " + numero + " è maggiore di 100!";
                testo.color = Color.green;
            }
            else
            {
                testo.text = "Il numero " + numero + " NON è maggiore di 100.";
                testo.color = Color.yellow;
            }
        }
    }
}