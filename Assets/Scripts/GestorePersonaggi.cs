using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic; 

public class GestoreDinamico : MonoBehaviour
{
    [System.Serializable]
    public class Personaggio
    {
        public string nome;
        public Sprite ritratto;
    }

    public TMP_Dropdown dropdown;
    public Image visualizzatoreImmagine;
    public List<Personaggio> listaPersonaggi;

    void Start()
    {
        PopolaDropdown();
    }

    void PopolaDropdown()
    {
        dropdown.ClearOptions();

        List<string> nomi = new List<string>();
        foreach (var p in listaPersonaggi)
        {
            nomi.Add(p.nome);
        }

        dropdown.AddOptions(nomi);

        if (listaPersonaggi.Count > 0) CambiaImmagine(0);
    }

    public void CambiaImmagine(int indice)
    {
        visualizzatoreImmagine.sprite = listaPersonaggi[indice].ritratto;
    }
}