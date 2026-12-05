using UnityEngine;

// ============================================================
// SCRIPT 1 of 6 - PlayerMove
// WHAT IT DOES: lets one player walk around with their own keys.
//   useArrowKeys = OFF  -> WASD
//   useArrowKeys = ON   -> Arrow keys
// Put this on BOTH player characters. One gets WASD, one gets arrows.
// ============================================================

public class PlayerMove : MonoBehaviour
{
    [Header("Who am I?")]
    public int playerNumber = 1;      // 1 or 2 (used in the "you were caught" message)
    public bool useArrowKeys = false; // false = WASD, true = arrow keys

    [Header("Feel")]
    public float speed = 4f;

    Rigidbody2D rb;
    Vector2 dir;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            Debug.LogError("PlayerMove: this object has no Rigidbody2D! Add one, set Body Type = Dynamic, Gravity Scale = 0.");
    }

    void Update()
    {
        // Stop moving when the game is over.
        if (GameManager.Instance != null && GameManager.Instance.GameOver)
        {
            dir = Vector2.zero;
            return;
        }

        float h = 0f;
        float v = 0f;

        if (useArrowKeys)
        {
            if (Input.GetKey(KeyCode.RightArrow)) h += 1f;
            if (Input.GetKey(KeyCode.LeftArrow))  h -= 1f;
            if (Input.GetKey(KeyCode.UpArrow))    v += 1f;
            if (Input.GetKey(KeyCode.DownArrow))  v -= 1f;
        }
        else
        {
            if (Input.GetKey(KeyCode.D)) h += 1f;
            if (Input.GetKey(KeyCode.A)) h -= 1f;
            if (Input.GetKey(KeyCode.W)) v += 1f;
            if (Input.GetKey(KeyCode.S)) v -= 1f;
        }

        dir = new Vector2(h, v).normalized; // .normalized = same speed diagonally
    }

    void FixedUpdate()
    {
        if (rb != null) rb.linearVelocity = dir * speed;
    }
}

