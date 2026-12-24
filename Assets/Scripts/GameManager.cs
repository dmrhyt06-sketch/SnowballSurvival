using System.Collections.Generic;
using UnityEngine;

// GAME MANAGER: Sahnedeki butun Interactable'lari bir LISTEDE tutar.
// Liste BASE TIPTE (List<Interactable>), icinde FireTrap, SnowFlake, IceCrystal karisik durur.
public class GameManager : MonoBehaviour
{
    private List<Interactable> items = new List<Interactable>();

    void Start()
    {
        // Sahnedeki butun Interactable cocuklarini bul, listeye ekle
        items.AddRange(FindObjectsByType<Interactable>(FindObjectsSortMode.None));

        // INTERFACE kullanimi: Respawn edilebilen nesneleri rastgele yerlere dagit
        foreach (Interactable item in items)
        {
            IRespawnable respawnable = item as IRespawnable;
            if (respawnable != null)
            {
                respawnable.Respawn();
            }
        }
    }

    void Update()
    {
        // POLIMORFIZM: ayni satir, her nesnede KENDI Animate'i calisir
        foreach (Interactable item in items)
        {
            item.Animate();
        }
    }
}
