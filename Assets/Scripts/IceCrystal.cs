using UnityEngine;

// CHILD CLASS 3: Buz kristali. Interactable'dan miras alir, IRespawnable'i uygular.
// Kartopu degince birkac saniye HIZ BONUSU verir. (amount = bonus saniyesi)
public class IceCrystal : Interactable, IRespawnable
{
    // OVERRIDE (virtual) + base: atanin donusune ek olarak takla atar
    public override void Animate()
    {
        base.Animate();                               // once atanin isi: Y ekseninde don
        transform.Rotate(90 * Time.deltaTime, 0, 0);  // sonra kendi isi: X ekseninde don
    }

    // OVERRIDE (abstract): hiz bonusu ver, sonra yer degistir
    protected override void Apply(Snowball ball)
    {
        ball.BoostTime += amount;   // guard: en fazla maxBoostTime olur
        Respawn();
    }

    // INTERFACE metodu: sadece on ya da arka duvarin yanina isinlan (riskli bolge)
    public void Respawn()
    {
        float x = Random.Range(-9f, 9f);
        float z = Random.value < 0.5f ? -8f : 8f;
        transform.position = new Vector3(x, 1f, z);
    }
}
