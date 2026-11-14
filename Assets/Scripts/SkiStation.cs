using UnityEngine;

public class SkiStation : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) GameState.I.SellAll();
    }
}
