using UnityEngine;
using TMPro; 
using UnityEngine.UI;

public class Ex1input : MonoBehaviour
{
    public TMP_InputField inputFieldNome;
    public TextMeshProUGUI testoRisultato;

    public void MostraNome()
    {
        string nomeInserito = inputFieldNome.text;

        if (!string.IsNullOrEmpty(nomeInserito))
        {
            testoRisultato.text = "Benvenuto, " + nomeInserito + "!";
        }
        else
        {
            testoRisultato.text = "Per favore, inserisci un nome.";
        }
    }
}