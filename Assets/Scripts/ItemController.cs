using UnityEngine;
public class ItemController : MonoBehaviour
{
    public float speed = 5f;

    void Start()
    {
        GetComponent<Rigidbody>().linearVelocity = Vector3.down * speed;
    }

    void Update()
    {
        if (transform.position.y < -1f) Destroy(gameObject);
    }
}