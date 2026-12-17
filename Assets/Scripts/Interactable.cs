using UnityEngine;

// BASE CLASS: Kartopuna dokunan her seyin ortak atasi.
// Dokunma kodu (OnTriggerEnter + GetComponent) SADECE burada yazili.
// Cocuklar (FireTrap, SnowFlake) sadece "ne olacagini" soyler.
public class Interactable : MonoBehaviour
{
    // protected: cocuklar bu alani kullanabilir, disaridakiler kullanamaz
    [SerializeField] protected float amount = 20f;

    // Ortak dokunma kodu: kartopu degince Apply'i cagirir
    private void OnTriggerEnter(Collider other)
    {
        Snowball ball = other.GetComponent<Snowball>();
        if (ball != null)
        {
            Apply(ball);
        }
    }

    // VIRTUAL: cocuklar bunu override edip kendi isini yazar
    protected virtual void Apply(Snowball ball)
    {
        // Ortak davranis: Console'a kim neye degdi yazar
        Debug.Log(ball.name + " -> " + gameObject.name);
    }
}
