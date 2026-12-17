using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    public TMP_Text moneyText, bagText, mapText;

    void Update()
    {
        var g = GameState.I;
        moneyText.text = $"{g.money:F0} €";
        bagText.text = $"Mochila {g.carried:F0}/{g.capacity:F0}";
        mapText.text = $"Mapa limpo {SnowField.I.CleanPercent:F1}%";
    }
}