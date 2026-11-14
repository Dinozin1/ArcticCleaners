using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState I;

    [Header("Dinheiro e mochila")]
    public float money = 0f;
    public float carried = 0f;
    public float capacity = 20f;

    [Header("Ferramenta manual")]
    public float cleanRate = 1f;        // neve por célula por segundo
    public float cleanRadius = 1.5f;    // metros
    public float moveSpeed = 5f;
    public float pricePerUnit = 1f;

    [Header("Estatísticas (úteis para o relatório SAD)")]
    public float totalEarned;
    public float totalSnowSold;

    void Awake() { I = this; }

    public float AddSnow(float amount)
    {
        float add = Mathf.Min(amount, capacity - carried);
        carried += add;
        return add;
    }

    public float SellAll()
    {
        float value = carried * pricePerUnit;
        money += value;
        totalEarned += value;
        totalSnowSold += carried;
        carried = 0f;
        return value;
    }

    public bool Spend(float cost)
    {
        if (money < cost) return false;
        money -= cost;
        return true;
    }
}