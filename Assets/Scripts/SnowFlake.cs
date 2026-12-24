using UnityEngine;

// CHILD CLASS 2: Kar tanesi. Interactable'dan miras alir, IRespawnable'i uygular.
// Kartopu toplayinca kari artar. (amount = eklenen kar)
// Animate'i override ETMEZ: atanin varsayilan donusunu kullanir.
public class SnowFlake : Interactable, IRespawnable
{
    // OVERRIDE (abstract): kari artir, sonra yer degistir
    protected override void Apply(Snowball ball)
    {
        ball.Snow += amount;   // guard: MaxSnow'u gecemez
        Respawn();
    }

    // INTERFACE metodu: haritanin herhangi bir yerine isinlan
    public void Respawn()
    {
        float x = Random.Range(-9f, 9f);
        float z = Random.Range(-9f, 9f);
        transform.position = new Vector3(x, 0.5f, z);
    }
}
