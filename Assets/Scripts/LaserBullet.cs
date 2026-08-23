using UnityEngine;

public class LaserBullet : MonoBehaviour
{
    [SerializeField] private float speed = 25f;
    [SerializeField] private float lifetime = 3f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<SliceableTarget>() != null)
        {
            other.GetComponent<SliceableTarget>().Slice();
            Destroy(gameObject);
        }
    }
}