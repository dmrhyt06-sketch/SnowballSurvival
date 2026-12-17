using UnityEngine;

// CHILD CLASS: Ates tuzagi. Interactable'dan miras alir.
// Kartopu degince kari azalir. (amount = hasar)
public class FireTrap : Interactable
{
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

    // OVERRIDE: atanin Apply'ini degistirir
    protected override void Apply(Snowball ball)
    {
        base.Apply(ball);      // once atanin isi (Console'a yaz)
        ball.Snow -= amount;   // sonra kendi isi: kari azalt
    }
}
