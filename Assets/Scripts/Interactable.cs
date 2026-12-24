using UnityEngine;

// ABSTRACT BASE CLASS: Kartopuna dokunan her seyin ortak atasi.
// abstract = bu siniftan dogrudan nesne olusturulamaz, sadece cocuklari kullanilir.
// Dokunma kodu (OnTriggerEnter + GetComponent) SADECE burada yazili.
// Cocuklar: FireTrap, SnowFlake, IceCrystal
public abstract class Interactable : MonoBehaviour
{
    // protected: cocuklar bu alani kullanabilir, disaridakiler kullanamaz
    [SerializeField] protected float amount = 20f;

    // Ortak dokunma kodu: kartopu degince Console'a yazar ve Apply'i cagirir
    private void OnTriggerEnter(Collider other)
    {
        Snowball ball = other.GetComponent<Snowball>();
        if (ball != null)
        {
            Debug.Log(ball.name + " -> " + gameObject.name);
            Apply(ball);
        }
    }

    // ABSTRACT: govdesi yok. Her cocuk bunu override etmek ZORUNDA.
    protected abstract void Apply(Snowball ball);

    // VIRTUAL: varsayilan hareket (kendi etrafinda doner).
    // Cocuk isterse override eder. GameManager bunu bir LISTE uzerinden cagirir.
    public virtual void Animate()
    {
        transform.Rotate(0, 90 * Time.deltaTime, 0);
    }
}
