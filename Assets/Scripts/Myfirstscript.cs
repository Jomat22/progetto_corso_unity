using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private int numero = 0;

    void Awake()
    {
        Debug.Log("Primo risveglio");
    }
    void Onable()
    {
        Debug.Log("mi sono abilitato");
    }
    void Start()
    {
        Debug.Log("Ciao sono il tuo primo script");
    }

    void Update()
    {
        Debug.Log("Debug, ad ogni frame");
    }
    void FixedUpdate()
    {
        Debug.Log("intervallo frame usato per la fisica");
    }
    void LateUpdate()
    {
        Debug.Log("Alla fine del frame");
    }
    void OnDisable()
    {
        Debug.Log("Mi sono disabilitato");
    }
    void OnDestroy()
    {
        Debug.Log("Distrugge il componente");
    }
}
