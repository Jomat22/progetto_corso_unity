using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class Ex2scroll : MonoBehaviour
{
    public GameObject buttonPrefab; 
    public Transform contentParent; 

    void Start()
    {
        Debug.Log("Script avviato correttamente!");
        GenerateButtons(20);
    }

    void GenerateButtons(int amount)
    {
        for (int i = 1; i <= amount; i++)
        {
            GameObject newButton = Instantiate(buttonPrefab, contentParent);
            
            Text standardText = newButton.GetComponentInChildren<Text>();
            TMP_Text tmpText = newButton.GetComponentInChildren<TMP_Text>();

            if (standardText != null) standardText.text = "Bottone " + i;
            if (tmpText != null) tmpText.text = "Bottone " + i;

            int index = i; 
            newButton.GetComponent<Button>().onClick.AddListener(() => {
                Debug.Log("Hai cliccato il bottone: " + index);
            });
        }
    }
}