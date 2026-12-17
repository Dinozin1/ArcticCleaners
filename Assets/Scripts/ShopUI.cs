// ShopUI.cs (no Canvas)
using System.Collections.Generic;
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    public GameObject panel;
    public Transform listRoot;
    public ShopRow rowPrefab;
    List<ShopRow> rows = new List<ShopRow>();

    void Start()
    {
        foreach (var u in ShopManager.I.items)
        {
            var r = Instantiate(rowPrefab, listRoot);
            r.Setup(u);
            rows.Add(r);
        }
        panel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            bool open = !panel.activeSelf;
            panel.SetActive(open);
            PlayerMove.InputEnabled = !open;   // pára a vista e a limpeza
            Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = open;
        }
        if (panel.activeSelf) foreach (var r in rows) r.Refresh();
    }
}