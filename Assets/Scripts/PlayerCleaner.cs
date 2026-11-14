using UnityEngine;

public class PlayerCleaner : MonoBehaviour
{
    public Transform cam;
    public float reach = 4f;   // distância máxima da pá (m)

    float nextStamp;

    void Update()
    {
        var g = GameState.I;
        if (!PlayerMove.InputEnabled) return;
        if (Cursor.lockState != CursorLockMode.Locked) return;
        if (!Input.GetMouseButton(0)) return;
        if (g.carried >= g.capacity) return;
        if (Time.time < nextStamp) return;

        nextStamp = Time.time + 1f / g.cleanRate;   // cleanRate = limpezas por segundo

        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, reach))
        {
            // orçamento infinito: limpa o círculo todo (limitado só pela mochila)
            float removed = SnowField.I.Clean(hit.point, g.cleanRadius,
                float.MaxValue, g.capacity - g.carried);
            g.AddSnow(removed);
        }
    }
}