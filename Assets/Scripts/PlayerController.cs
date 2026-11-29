using UnityEngine;
using UnityEngine.InputSystem;


public class BasketController : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] AudioClip appleSE;
    [SerializeField] AudioClip bombSE;
    [SerializeField] GameObject explosionPrefab;

    AudioSource aud;
    void Start()
    {
        aud = GetComponent<AudioSource>();
    }

    void Update()
    {

        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.isPressed) return;

        Ray ray = Camera.main.ScreenPointToRay(pointer.position.ReadValue());
        if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance))
        {
            Vector3 p = ray.GetPoint(distance);
            float x = Mathf.Clamp(Mathf.Round(p.x), -5, 5);
            float z = Mathf.Clamp(Mathf.Round(p.z), -5, 5);
            transform.position = new Vector3(x, 3, z);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Apple"))
        {
            gameManager.GetApple();
            aud.PlayOneShot(appleSE);
            Destroy(other.gameObject);
        }
        if (other.CompareTag("Bomb")) 
        {
            gameManager.GetBomb();
            aud.PlayOneShot(bombSE);
            if (explosionPrefab != null)
            {
                GameObject fx = Instantiate(explosionPrefab, other.transform.position, Quaternion.identity);
                Destroy(fx, 2f);
            }
            Destroy(other.gameObject);
        }
    }
} 