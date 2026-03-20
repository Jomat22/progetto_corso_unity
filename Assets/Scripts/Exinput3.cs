using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Exinput3 : MonoBehaviour
{
    public TMP_InputField inputNome;
    public TMP_InputField inputEmail;
    public TMP_InputField inputMessaggio;
    public TextMeshProUGUI testoStato;

    public void ValidaModulo()
    {
        bool ok = true;

        TMP_InputField[] campi = { inputNome, inputEmail, inputMessaggio };

        foreach (var campo in campi)
        {
            if (string.IsNullOrWhiteSpace(campo.text))
            {
                campo.image.color = new Color(1f, 0.5f, 0.5f); 
                ok = false;
            }
            else
            {
                campo.image.color = Color.white;
            }
        }

        if (ok)
        {
            testoStato.text = "Messaggio inviato con successo!";
            testoStato.color = Color.green;
            Debug.Log("Dati pronti per l'invio: " + inputNome.text);
        }
        else
        {
            testoStato.text = "Errore: Compila tutti i campi in rosso.";
            testoStato.color = Color.red;
        }
    }
}