using UnityEngine;

// ============================================================
// SCRIPT 5 of 6 - MonsterChase
// WHAT IT DOES: at night the monster appears, creeps toward you from far away,
// runs at you when it gets close, and if it touches a player that player is caught.
// During the day it hides and does nothing.
// ============================================================

public class MonsterChase : MonoBehaviour
{
    [Header("Clock in the scene")]
    public DayNightCycle clock;

    [Header("The two players (drag both characters here)")]
    public Transform[] players;

    [Header("The monster's body picture (it hides during the day)")]
    public SpriteRenderer body;

    [Header("Feel")]
    public float chaseSpeed = 3.2f;   // when it is close and hunting
    public float stalkSpeed = 1.1f;   // when it is far away and creeping
    public float stalkDistance = 8f;  // closer than this = it starts running
    public float catchDistance = 0.7f;

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            Debug.LogError("MonsterChase: this object has no Rigidbody2D! Add one, set Body Type = Dynamic, Gravity Scale = 0.");
    }

    void FixedUpdate()
    {
        bool night = clock == null || clock.IsNight;

        if (body != null) body.enabled = night;  // visible only at night
        if (!night) return;
        if (GameManager.Instance != null && GameManager.Instance.GameOver) return;

        Transform target = NearestPlayer();
        if (target == null) return;

        Vector2 me = rb.position;
        Vector2 toTarget = (Vector2)target.position - me;
        float distance = toTarget.magnitude;
        if (distance < 0.001f) return;

        float speed = distance > stalkDistance ? stalkSpeed : chaseSpeed;
        rb.linearVelocity = (toTarget / distance) * speed;

        if (distance <= catchDistance) Catch(target);
    }

    Transform NearestPlayer()
    {
        Transform best = null;
        float bestDist = Mathf.Infinity;

        if (players == null) return null;

        foreach (Transform p in players)
        {
            if (p == null) continue;
            float d = Vector2.Distance(rb.position, new Vector2(p.position.x, p.position.y));
            if (d < bestDist) { bestDist = d; best = p; }
        }
        return best;
    }

    void Catch(Transform victim)
    {
        string who = "A PLAYER";
        PlayerMove pm = victim.GetComponent<PlayerMove>();
        if (pm != null) who = "PLAYER " + pm.playerNumber;

        Debug.Log("Monster caught " + victim.name);

        if (GameManager.Instance != null)
            GameManager.Instance.PlayerCaught(who);
    }
}

