using UnityEngine;

// CHILD CLASS 1: Ates tuzagi. Interactable'dan miras alir.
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

    // OVERRIDE (virtual): donmek yerine saga sola gidip gelir
    public override void Animate()
    {
        float x = Mathf.Sin(Time.time * moveSpeed) * moveDistance;
        transform.position = startPosition + new Vector3(x, 0, 0);
    }

    // OVERRIDE (abstract): kari azalt
    protected override void Apply(Snowball ball)
    {
        ball.Snow -= amount;
    }
}
