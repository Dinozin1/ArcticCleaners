using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager I;
    public List<UpgradeDef> items;
    public Transform spawnPoint;          // junto à estação
    public float avgDistance = 60f;       // distância média de ida (m) até à neve

    Dictionary<UpgradeDef, int> levels = new Dictionary<UpgradeDef, int>();

    void Awake()
    {
        I = this;
        foreach (var u in items) levels[u] = 0;
    }

    public int Level(UpgradeDef u) => levels[u];
    public bool MaxedOut(UpgradeDef u) => levels[u] >= u.maxLevel;
    public float Cost(UpgradeDef u) => u.baseCost * Mathf.Pow(u.costGrowth, levels[u]);

    // Rendimento estimado do jogador a limpar à mão (€/min).
    // rate = limpezas por segundo; cada limpeza apaga um círculo de raio 'radius'.
    float ManualIncomePerMin(float rate, float radius, float cap, float speed)
    {
        float perStamp = Mathf.PI * radius * radius * SnowField.I.snowPerSquareMeter;
        float cleanTime = (cap / perStamp) / rate;      // tempo para encher a mochila
        float travelTime = 2f * avgDistance / speed;    // ida e volta à estação
        return cap / (cleanTime + travelTime) * 60f * GameState.I.pricePerUnit;
    }

    // Ganho adicional em €/min se comprares este item
    public float GainPerMin(UpgradeDef u)
    {
        var g = GameState.I;
        float now = ManualIncomePerMin(g.cleanRate, g.cleanRadius, g.capacity, g.moveSpeed);
        switch (u.kind)
        {
            case UpgradeDef.Kind.CleanRate:
                return ManualIncomePerMin(g.cleanRate + u.amountPerLevel, g.cleanRadius, g.capacity, g.moveSpeed) - now;
            case UpgradeDef.Kind.Radius:
                return ManualIncomePerMin(g.cleanRate, g.cleanRadius + u.amountPerLevel, g.capacity, g.moveSpeed) - now;
            case UpgradeDef.Kind.Capacity:
                return ManualIncomePerMin(g.cleanRate, g.cleanRadius, g.capacity + u.amountPerLevel, g.moveSpeed) - now;
            case UpgradeDef.Kind.Speed:
                return ManualIncomePerMin(g.cleanRate, g.cleanRadius, g.capacity, g.moveSpeed + u.amountPerLevel) - now;
            default:   // Robot ou Plow
                return u.prefab.GetComponent<AutoCleaner>().IncomePerMin(g.pricePerUnit);
        }
    }

    // Rendimento total atual (jogador + automação), para estimar quando dá para comprar
    public float CurrentIncomePerMin()
    {
        var g = GameState.I;
        float total = ManualIncomePerMin(g.cleanRate, g.cleanRadius, g.capacity, g.moveSpeed);
        foreach (var u in items)
            if (u.kind == UpgradeDef.Kind.Robot || u.kind == UpgradeDef.Kind.Plow)
                total += levels[u] * u.prefab.GetComponent<AutoCleaner>().IncomePerMin(g.pricePerUnit);
        return total;
    }

    // Item com menor tempo de retorno (a "melhor compra" sugerida)
    public UpgradeDef BestItem()
    {
        UpgradeDef best = null;
        float bestRoi = float.MaxValue;
        foreach (var u in items)
        {
            if (MaxedOut(u)) continue;
            float gain = GainPerMin(u);
            if (gain <= 0.01f) continue;
            float roi = Cost(u) / gain;
            if (roi < bestRoi) { bestRoi = roi; best = u; }
        }
        return best;
    }

    public bool Buy(UpgradeDef u)
    {
        var g = GameState.I;
        if (MaxedOut(u)) return false;

        float cost = Cost(u), gain = GainPerMin(u), before = g.money;
        bool wasBest = BestItem() == u;
        if (!g.Spend(cost)) return false;

        levels[u]++;
        DecisionLog.Write(u.title, levels[u], cost, before, gain, gain > 0 ? cost / gain : 0, wasBest);

        switch (u.kind)
        {
            case UpgradeDef.Kind.CleanRate: g.cleanRate += u.amountPerLevel; break;
            case UpgradeDef.Kind.Radius:    g.cleanRadius += u.amountPerLevel; break;
            case UpgradeDef.Kind.Capacity:  g.capacity += u.amountPerLevel; break;
            case UpgradeDef.Kind.Speed:     g.moveSpeed += u.amountPerLevel; break;
            default: Instantiate(u.prefab, spawnPoint.position, Quaternion.identity); break;
        }
        return true;
    }
}