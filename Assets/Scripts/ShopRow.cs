// ShopRow.cs (no prefab da linha)
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopRow : MonoBehaviour
{
    public TMP_Text title, info;
    public Button buy;
    UpgradeDef def;

    public void Setup(UpgradeDef d)
    {
        def = d;
        buy.onClick.AddListener(() => ShopManager.I.Buy(def));
    }

    public void Refresh()
    {
        var s = ShopManager.I;
        float cost = s.Cost(def), gain = s.GainPerMin(def);
        float money = GameState.I.money;

        title.text = $"{def.title} (nível {s.Level(def)})" + (s.BestItem() == def ? "  ★ melhor retorno" : "");

        string txt = $"Custo {cost:F0} €  |  +{gain:F1} €/min  |  Retorno {(gain > 0 ? cost / gain : 0):F1} min";
        if (money < cost)
            txt += $"  |  Faltam ~{(cost - money) / Mathf.Max(1f, s.CurrentIncomePerMin()):F1} min";
        info.text = txt;

        buy.interactable = money >= cost && !s.MaxedOut(def);
    }
}
