using UnityEngine;

// INCREASES: Kar tanesi. Kartopu toplayinca kari artar.
public class SnowFlake : MonoBehaviour
{
    [SerializeField] private float amount = 20f;

    void Update()
    {
        // Kendi etrafinda doner, dikkat ceksin
        transform.Rotate(0, 90 * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        Snowball ball = other.GetComponent<Snowball>();
        if (ball != null)
        {
            ball.Snow += amount; // guard: MaxSnow'u gecemez

            // Yok olmak yerine haritada rastgele yere isinlanir
            float x = Random.Range(-9f, 9f);
            float z = Random.Range(-9f, 9f);
            transform.position = new Vector3(x, 0.5f, z);
        }
    }
}
