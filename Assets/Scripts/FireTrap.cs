using UnityEngine;

// DECREASES: Ates tuzagi. Kartopu degince kari azalir.
public class FireTrap : MonoBehaviour
{
    [SerializeField] private float damage = 25f;
    [SerializeField] private float moveDistance = 3f;
    [SerializeField] private float moveSpeed = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Ates saga sola gidip gelir (dusman gibi)
        float x = Mathf.Sin(Time.time * moveSpeed) * moveDistance;
        transform.position = startPosition + new Vector3(x, 0, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        Snowball ball = other.GetComponent<Snowball>();
        if (ball != null)
        {
            ball.Snow -= damage; // property'nin setter'i calisir (guard)
        }
    }
}
