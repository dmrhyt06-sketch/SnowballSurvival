# Snowball Survival – Unity 3D

## Mini explanation
Oyuncu bir kartopunu WASD / ok tuşlarıyla kontrol eder. Kartopu zamanla erir; **ateşe** (FireTrap) değince kar kaybeder, **kar tanesi** (SnowFlake) toplayınca büyür, **buz kristali** (IceCrystal) alınca birkaç saniye hızlanır. **Yenilikçi fikir:** topun boyutu = canı; kar azaldıkça top küçülür ama hızlanır (risk/ödül). Amaç olabildiğince uzun süre erimeden dayanmak.

*The player controls a snowball that slowly melts. Fire traps take snow away, snowflakes give snow back, ice crystals give a short speed boost. The ball's size is its health: a smaller ball is faster. The goal is to survive as long as possible.*

## Controls
- WASD / Arrow keys: move
- R: restart after melting

## OOP MAP (final checklist)

| # | Checklist item | File / Class | Concept (what we learned) |
|---|---|---|---|
| 1 | ALL fields private / protected / `[SerializeField] private` | All files in `Assets/Scripts` – no public field anywhere | **Encapsulation**, access modifiers (`private`, `protected`), `[SerializeField]` |
| 1 | Property with guard in setter (1) | `Snowball.cs` → `Snowball.Snow` (clamped to 0 … MaxSnow) | **Property, setter guard**, backing field |
| 1 | Property with guard in setter (2) | `Snowball.cs` → `Snowball.BoostTime` (clamped to 0 … maxBoostTime) | **Property, setter guard** |
| 1 | Calculated get-only properties | `Snowball.cs` → `IsAlive`, `SnowPercent` | **Calculated (read-only) property** |
| 2 | Normal C# class (not MonoBehaviour) with constructor with parameters, used in the game | `BallStats.cs` → `BallStats(string name, float speed, float maxSnow)`; created with `new` in `Snowball.Start()` | **Data class, constructor, `new`, `this`**, read-only properties |
| 3 | 1 base class | `Interactable.cs` → `Interactable : MonoBehaviour` | **Inheritance**, base class, shared code (OnTriggerEnter written once) |
| 3 | At least 3 child classes | `FireTrap.cs` → `FireTrap : Interactable`<br>`SnowFlake.cs` → `SnowFlake : Interactable`<br>`IceCrystal.cs` → `IceCrystal : Interactable` | **Inheritance**, child classes |
| 4 | virtual / override method | `Interactable.Animate()` is `virtual`; overridden in `FireTrap` (sways) and `IceCrystal` (uses `base.Animate()` + extra spin); `SnowFlake` keeps the default | **virtual / override, `base.`**, default behaviour |
| 4 | …called through a list of the base type | `GameManager.cs` → `List<Interactable> items`; `Update()` calls `item.Animate()` for every item | **Polymorphism**, `List<BaseType>`, dynamic dispatch |
| 4 | `protected` field used by children | `Interactable.amount` (damage / snow / boost seconds) | **protected** access |
| 5 | Abstract base class | `Interactable.cs` → `public abstract class Interactable` | **abstract class** (cannot be instantiated) |
| 5 | At least 1 abstract method | `Interactable.Apply(Snowball ball)` is `abstract`; each child must override it (`FireTrap` −snow, `SnowFlake` +snow, `IceCrystal` +boost) | **abstract method**, override |
| 5 | 1 interface | `IRespawnable.cs` → `interface IRespawnable { void Respawn(); }` | **Interface** (contract) |
| 5 | Interface used in at least 2 classes | `SnowFlake : Interactable, IRespawnable` and `IceCrystal : Interactable, IRespawnable` (each `Respawn()` is different); `GameManager.Start()` uses them through `IRespawnable` | **Interface implementation**, `as` cast, polymorphism through interface |
| 6 | At least 6 own classes, no class that does everything | 7 classes + 1 interface (see below) | **Single responsibility** |

### Classes and their single job
| Class | Job |
|---|---|
| `BallStats` | Holds the ball's fixed data (name, speed, max snow) |
| `Snowball` | Player: movement, snow value, boost, HUD text, restart |
| `Interactable` (abstract) | Shared touch detection; defines `Apply` (abstract) and `Animate` (virtual) |
| `FireTrap` | Moves left/right, decreases snow |
| `SnowFlake` | Spins, increases snow, respawns |
| `IceCrystal` | Spins and tumbles, gives speed boost, respawns near walls |
| `GameManager` | Keeps a `List<Interactable>`, respawns `IRespawnable` items at start, animates all items |
| `IRespawnable` (interface) | Contract: "this object can move to a new place" |

## How it runs (one touch)
1. Snowball enters a trigger → Unity calls `Interactable.OnTriggerEnter` (inherited by the child).
2. `GetComponent<Snowball>()` is not null → `Apply(ball)` runs the **child's** version (FireTrap / SnowFlake / IceCrystal).
3. The change goes through the guarded property (`Snow` or `BoostTime`), so the value always stays in range.

Unity version: 6000.3.10f1 – scene: `Assets/Scenes/Game.unity`
