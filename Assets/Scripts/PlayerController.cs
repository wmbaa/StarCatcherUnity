using UnityEngine;
using UnityEngine.InputSystem;

// Wadah penangkap: panah kiri/kanan, A/D, atau tombol layar
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float minX = -8f;
    public float maxX = 8f;

    Rigidbody2D rb;
    float direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void Update()
    {
        float dir = 0f;
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) dir -= 1f;
            if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) dir += 1f;
        }
        if (HoldButton.LeftHeld) dir -= 1f;
        if (HoldButton.RightHeld) dir += 1f;

        direction = Mathf.Clamp(dir, -1f, 1f);
    }

    void FixedUpdate()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || !gm.IsRunning) return;

        Vector2 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x + direction * gm.playerSpeed * Time.fixedDeltaTime, minX, maxX);
        rb.MovePosition(pos);
    }
}
