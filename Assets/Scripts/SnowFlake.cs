using UnityEngine;

// CHILD CLASS: Kar tanesi. Interactable'dan miras alir.
// Kartopu toplayinca kari artar. (amount = eklenen kar)
public class SnowFlake : Interactable
{
    void Update()
    {
        // Kendi etrafinda doner, dikkat ceksin
        transform.Rotate(0, 90 * Time.deltaTime, 0);
    }

    // OVERRIDE: atanin Apply'ini degistirir
    protected override void Apply(Snowball ball)
    {
        base.Apply(ball);      // once atanin isi (Console'a yaz)
        ball.Snow += amount;   // guard: MaxSnow'u gecemez

        // Yok olmak yerine haritada rastgele yere isinlanir
        float x = Random.Range(-9f, 9f);
        float z = Random.Range(-9f, 9f);
        transform.position = new Vector3(x, 0.5f, z);
    }
}
