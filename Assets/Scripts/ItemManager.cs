using UnityEngine;



public class ItemManager : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject bombPrefab;
    public float interval = 1f;
    public float speed = 3f;
    public float bombRate = 0.2f;

    float timer = 0;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < interval) return;
        timer = 0;

        GameObject prefab = Random.value < bombRate ? bombPrefab : applePrefab;
        Vector3 pos = new Vector3(Random.Range(-5, 5), 15, Random.Range(-5, 5));
        GameObject item = Instantiate(prefab, pos, Quaternion.identity);
        item.GetComponent<ItemController>().speed = speed;
    }

    public void SetParameter(float interval, float speed, float bombRate)
    {
        this.interval = interval;
        this.speed = speed;
        this.bombRate = bombRate;
    }
}