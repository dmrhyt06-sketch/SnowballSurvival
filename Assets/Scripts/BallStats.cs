// DATA CLASS: Normal bir C# sinifi (MonoBehaviour DEGIL).
// Kartopunun sabit ozelliklerini tutar: adi, hizi, en fazla kar miktari.
public class BallStats
{
    // private alanlar: disaridan dogrudan degistirilemez
    private string name;
    private float speed;
    private float maxSnow;

    // Constructor (yapici): "new BallStats(...)" yazinca calisir
    public BallStats(string name, float speed, float maxSnow)
    {
        this.name = name;
        this.speed = speed;
        this.maxSnow = maxSnow;
    }

    // Property'ler: sadece okunabilir (get), disaridan degistirilemez
    public string Name
    {
        get { return name; }
    }

    public float Speed
    {
        get { return speed; }
    }

    public float MaxSnow
    {
        get { return maxSnow; }
    }
}
