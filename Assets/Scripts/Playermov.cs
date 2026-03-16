using UnityEngine;

public class Playermov : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private GameObject _spherePrefab;
    [SerializeField] private Transform _spawnPoint;
    
    private Vector3 _direction;

    void Awake() => Debug.Log("1. Awake chiamato");
    void OnEnable() => Debug.Log("2. OnEnable chiamato");
    void Start() => Debug.Log("3. Start chiamato");

    void Update()
    {

        _direction = Vector3.zero;

        if (Input.GetKey(KeyCode.W)) { _direction += Vector3.forward; }
        if (Input.GetKey(KeyCode.S)) { _direction += Vector3.back; }
        if (Input.GetKey(KeyCode.A)) { _direction += Vector3.left; }
        if (Input.GetKey(KeyCode.D)) { _direction += Vector3.right; }


        if (_direction != Vector3.zero)
        {
            transform.Translate(_direction * _speed * Time.deltaTime);
        }

        Debug.Log("Posizione Globale: " + transform.position);
        Debug.Log("Posizione Locale: " + transform.localPosition);


        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnSphere();
        }
    }


    void FixedUpdate()
    {

        Debug.Log("FixedUpdate in esecuzione");
    }


    void OnDisable() => Debug.Log("OnDisable chiamato");
    void OnDestroy() => Debug.Log("OnDestroy chiamato");


    void SpawnSphere()
    {
        if (_spherePrefab != null && _spawnPoint != null)
        {
            Instantiate(_spherePrefab, _spawnPoint.position, Quaternion.identity);
            Debug.Log("Prefab istanziato!");
        }
        else
        {
            Debug.LogWarning("Prefab non istanziato!");
        }
    }
}