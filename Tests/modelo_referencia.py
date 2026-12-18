"""Réplica independente do modelo de decisão do Arctic Cleaners (ShopManager.cs).
Serve para calcular os valores esperados dos testes T1-T5 sem usar o Unity.
Uso: python modelo_referencia.py
"""
import math

SNOW_PER_M2 = 1.7      # SnowField.snowPerSquareMeter
AVG_DIST = 60.0        # ShopManager.avgDistance (m)

ITEMS = {  # nome: (tipo, baseCost, growth, amountPerLevel, maxLevel)
    "Pá melhor":    ("rate",   40, 1.40, 1.0,  10),
    "Pá larga":     ("radius", 60, 1.45, 0.15, 8),
    "Mochila maior":("cap",    30, 1.30, 25.0, 12),
    "Botas":        ("speed",  50, 1.35, 0.8,  8),
}

def income(rate, radius, cap, speed, price=1.0, dist=AVG_DIST):
    per_stamp = math.pi * radius**2 * SNOW_PER_M2
    clean_t = (cap / per_stamp) / rate
    travel_t = 2 * dist / speed
    return cap / (clean_t + travel_t) * 60 * price

def state0():
    return dict(rate=5.0, radius=0.5, cap=100.0, speed=5.0)

def gain(item, s, price=1.0, dist=AVG_DIST):
    kind, _, _, amt, _ = ITEMS[item]
    now = income(s["rate"], s["radius"], s["cap"], s["speed"], price, dist)
    t = dict(s)
    key = {"rate": "rate", "radius": "radius", "cap": "cap", "speed": "speed"}[kind]
    t[key] += amt
    return income(t["rate"], t["radius"], t["cap"], t["speed"], price, dist) - now

def cost(item, level):
    _, base, g, _, _ = ITEMS[item]
    return base * g**level

def apply(item, s):
    kind = ITEMS[item][0]
    s[kind if kind != "cap" else "cap"] += ITEMS[item][3]

def table(s, levels, price=1.0, dist=AVG_DIST):
    rows = []
    for it in ITEMS:
        c = cost(it, levels[it]); g = gain(it, s, price, dist)
        rows.append((it, c, g, c / g if g > 0.01 else float("inf")))
    return rows

def best_roi(s, levels, price=1.0, dist=AVG_DIST):
    return min(table(s, levels, price, dist), key=lambda r: r[3])[0]

def cheapest(s, levels, price=1.0, dist=AVG_DIST):  # política de referência
    return min(ITEMS, key=lambda it: cost(it, levels[it]))

def simulate(policy, minutes=30, price=1.0, dist=AVG_DIST):
    s = state0(); lv = {k: 0 for k in ITEMS}; money = 0.0; t = 0.0; dt = 0.1
    log = []
    while t < minutes * 60:
        money += income(s["rate"], s["radius"], s["cap"], s["speed"], price, dist) * dt / 60
        pick = policy(s, lv, price, dist)
        if pick and lv[pick] < ITEMS[pick][4] and money >= cost(pick, lv[pick]):
            money -= cost(pick, lv[pick]); lv[pick] += 1; apply(pick, s)
            log.append((round(t, 1), pick, lv[pick]))
        t += dt
    return income(s["rate"], s["radius"], s["cap"], s["speed"], price, dist), log

if __name__ == "__main__":
    s = state0(); lv = {k: 0 for k in ITEMS}
    print(f"Rendimento inicial: {income(**s):.2f} EUR/min")
    print("\nT1 - estado inicial (item, custo, ganho EUR/min, retorno min)")
    for r in table(s, lv): print(f"  {r[0]:14s} {r[1]:6.1f} {r[2]:7.2f} {r[3]:6.2f}")
    print("Melhor (menor retorno):", best_roi(s, lv))
    print("\nT4 - cenário: distância média 60 -> 30 m")
    s2 = state0()
    print(f"  rendimento base {income(**s2):.2f} | alt {income(**s2, dist=30):.2f}")
    for r in table(s2, lv, dist=30): print(f"  {r[0]:14s} {r[1]:6.1f} {r[2]:7.2f} {r[3]:6.2f}")
    print("  Melhor (alt):", best_roi(s2, lv, dist=30))
    print("\nT4b - cenário: preço 1 -> 2 EUR/unidade (ROI deve metade)")
    for r in table(s2, lv, price=2.0): print(f"  {r[0]:14s} {r[1]:6.1f} {r[2]:7.2f} {r[3]:6.2f}")
    print("\nSimulação 30 min (rendimento final EUR/min):")
    for name, pol in (("ROI", best_roi), ("mais barato", cheapest)):
        inc, log = simulate(pol)
        print(f"  {name:12s} {inc:7.2f}  compras={len(log)}  primeiras={log[:6]}")
    print("\nDeterminismo (T5): duas execuções idênticas ->",
          simulate(best_roi)[0] == simulate(best_roi)[0])
