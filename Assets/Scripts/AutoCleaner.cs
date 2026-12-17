using UnityEngine;

public class AutoCleaner : MonoBehaviour
{
    public float cleanRate = 3f, radius = 1f, capacity = 150f, speed = 3f, searchRadius = 80f;

    public float IncomePerMin(float price)
    {
        float perStamp = Mathf.PI * radius * radius * SnowField.I.snowPerSquareMeter;
        float cleanTime = (capacity / perStamp) / cleanRate;
        float travel = searchRadius / speed;
        return capacity / (cleanTime + travel) * 60f * price;
    }
}