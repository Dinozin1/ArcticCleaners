using UnityEngine;

[CreateAssetMenu(menuName = "Snow/Upgrade")]
public class UpgradeDef : ScriptableObject
{
    public string title;
    public enum Kind { CleanRate, Radius, Capacity, Speed, Robot, Plow }
    public Kind kind;
    public float baseCost = 50f;
    public float costGrowth = 1.35f;
    public float amountPerLevel = 0.5f;   // melhorias manuais
    public int maxLevel = 20;
    public GameObject prefab;             // só para Robot e Plow
}