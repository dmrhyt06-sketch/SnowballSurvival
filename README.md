# Snowball Survival – Unity 3D

Oyuncu bir kartopunu WASD / ok tuşlarıyla kontrol eder. Kartopu zamanla erir, ateşe değince çok kar kaybeder, kar tanelerini toplayınca büyür. **Yenilikçi fikir:** topun boyutu = canı; kar azaldıkça top küçülür ama hızlanır (risk/ödül). Amaç olabildiğince uzun süre erimeden dayanmak.

## Roller
- **Main character** = `Snowball` (oyuncunun kontrol ettiği kartopu)
- **Protected value** = `Snow` (kar miktarı, 0 ile MaxSnow arasında; `IsAlive`, `SnowPercent` hesaplanan property'ler)
- **Decreases it** = `FireTrap` (gidip gelen ateş küpleri) + zamanla erime
- **Increases it** = `SnowFlake` (kar tanesi, toplanınca başka yere ışınlanır)
- **Data class** = `BallStats(name, speed, maxSnow)` – `Snowball.Start()` içinde `new` ile oluşturulur

## Step 2 – Kalıtım (inheritance)
- **Base class** = `Interactable : MonoBehaviour` – kartopuna dokunan her şeyin atası
  - Ortak dokunma kodu (`OnTriggerEnter` + `GetComponent`) sadece burada yazılı
  - `protected float amount` – çocukların kullandığı ortak alan
  - `protected virtual void Apply(Snowball ball)` – ortak iş: Console'a kimin neye değdiğini yazar
- **Child 1** = `FireTrap : Interactable` – `Apply`'ı override eder, `base.Apply()` sonra karı `amount` kadar azaltır
- **Child 2** = `SnowFlake : Interactable` – `Apply`'ı override eder, `base.Apply()` sonra karı `amount` kadar artırır ve ışınlanır

## Kontroller
- WASD / Ok tuşları: hareket
- R: eridikten sonra yeniden başla

Unity sürümü: 6000.3.10f1 – sahne: `Assets/Scenes/Game.unity`
