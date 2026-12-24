using UnityEngine;
using UnityEngine.SceneManagement;

// MAIN CHARACTER: Oyuncunun kontrol ettigi kartopu.
// YENILIKCI FIKIR: Kartopunun BOYUTU = CANI. Kar azaldikca top kuculur
// ama hizlanir. Ekranda can bari yok, topun boyuna bakarak anlarsin.
public class Snowball : MonoBehaviour
{
    // Inspector'dan ayarlanan degerler
    [SerializeField] private string ballName = "Snowball";
    [SerializeField] private float speed = 5f;
    [SerializeField] private float maxSnow = 100f;
    [SerializeField] private float meltPerSecond = 3f;
    [SerializeField] private float boostMultiplier = 1.5f;
    [SerializeField] private float maxBoostTime = 10f;

    private BallStats stats;   // data class nesnesi
    private Rigidbody rb;
    private float snow;        // korunan deger (protected value)
    private float boostTime;   // 2. korunan deger: kalan hiz bonusu (saniye)
    private float survivedTime;

    // PROTECTED VALUE: Setter'da koruma (guard) var.
    // Kar asla 0'in altina, asla MaxSnow'un ustune cikamaz.
    public float Snow
    {
        get { return snow; }
        set
        {
            if (value < 0)
            {
                value = 0;
            }
            if (value > stats.MaxSnow)
            {
                value = stats.MaxSnow;
            }
            snow = value;
        }
    }

    // 2. GUARD'LI PROPERTY: hiz bonusu 0 ile maxBoostTime arasinda kalir.
    // IceCrystal artirir, Update her saniye azaltir.
    public float BoostTime
    {
        get { return boostTime; }
        set
        {
            if (value < 0)
            {
                value = 0;
            }
            if (value > maxBoostTime)
            {
                value = maxBoostTime;
            }
            boostTime = value;
        }
    }

    // CALCULATED PROPERTY (sadece get): hesaplanan degerler
    public bool IsAlive
    {
        get { return snow > 0; }
    }

    // 0 ile 1 arasi: 1 = dolu, 0 = bos
    public float SnowPercent
    {
        get { return snow / stats.MaxSnow; }
    }

    void Start()
    {
        // MonoBehaviour'da constructor yok, baslangic degerleri burada
        stats = new BallStats(ballName, speed, maxSnow);
        rb = GetComponent<Rigidbody>();
        Snow = stats.MaxSnow;
        BoostTime = 0;
        survivedTime = 0;
    }

    void Update()
    {
        if (!IsAlive)
        {
            rb.linearVelocity = Vector3.zero;
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(0); // yeniden baslat
            }
            return;
        }

        survivedTime += Time.deltaTime;

        // Zamanla erime (deger azalir)
        Snow -= meltPerSecond * Time.deltaTime;

        // Yenilikci fikir 1: boyut = kar miktari
        float size = 0.3f + SnowPercent;
        transform.localScale = new Vector3(size, size, size);

        // Yenilikci fikir 2: kucuk top daha hizli (1x ile 2x arasi)
        float currentSpeed = stats.Speed * (2f - SnowPercent);

        // Buz kristali bonusu: sure bitene kadar daha hizli
        if (BoostTime > 0)
        {
            BoostTime -= Time.deltaTime;   // guard: 0'in altina inmez
            currentSpeed = currentSpeed * boostMultiplier;
        }

        // Klavye ile hareket (WASD / ok tuslari)
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        rb.linearVelocity = new Vector3(h * currentSpeed, rb.linearVelocity.y, v * currentSpeed);
    }

    // Ekrana basit yazi
    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(20, 20, 600, 40), stats.Name + "  Kar: " + (int)Snow + " / " + stats.MaxSnow);
        GUI.Label(new Rect(20, 60, 600, 40), "Sure: " + (int)survivedTime + " sn");

        if (BoostTime > 0)
        {
            GUI.Label(new Rect(20, 150, 600, 40), "HIZ BONUSU: " + BoostTime.ToString("0.0") + " sn");
        }

        if (!IsAlive)
        {
            GUI.Label(new Rect(20, 110, 800, 40), "ERIDIN! " + (int)survivedTime + " saniye dayandin. R = tekrar");
        }
    }
}
