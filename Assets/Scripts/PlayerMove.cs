using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    public Transform cam;
    public float mouseSensitivity = 3f;

    // A loja vai usar isto para parar a vista e a limpeza quando estiver aberta
    public static bool InputEnabled = true;

    CharacterController cc;
    float vy, pitch;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        LockCursor(true);
    }

    void Update()
    {
        // Esc liberta o rato; clicar na janela volta a prendê-lo
        if (Input.GetKeyDown(KeyCode.Escape)) LockCursor(false);
        else if (InputEnabled && Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            LockCursor(true);

        if (InputEnabled && Cursor.lockState == CursorLockMode.Locked)
        {
            // Olhar: o rato roda o corpo (esq/dir) e a câmara (cima/baixo)
            transform.Rotate(0f, Input.GetAxis("Mouse X") * mouseSensitivity, 0f);
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity, -80f, 80f);
            cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        // Andar em relação ao sítio para onde o corpo está virado
        Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        Vector3 dir = transform.TransformDirection(Vector3.ClampMagnitude(input, 1f));

        vy = cc.isGrounded ? -1f : vy + Physics.gravity.y * Time.deltaTime;
        cc.Move((dir * GameState.I.moveSpeed + Vector3.up * vy) * Time.deltaTime);
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}