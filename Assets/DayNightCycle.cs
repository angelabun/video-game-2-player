using UnityEngine;
using UnityEngine.Events;

// ============================================================
// SCRIPT 2 of 6 - DayNightCycle  (the game clock)
// WHAT IT DOES: runs 3 cycles of DAY -> NIGHT -> DAY -> NIGHT -> DAY -> NIGHT,
// and fades a black screen in at night so the mall gets dark.
// It also shouts "day started", "night started" and "cycle ended" so other
// scripts can react. You don't have to fill in those hooks if you don't want to.
// ============================================================

public class DayNightCycle : MonoBehaviour
{
    [Header("Timing (seconds)")]
    public float dayLength = 60f;
    public float nightLength = 60f;
    public int totalCycles = 3;

    [Header("Darkness")]
    public SpriteRenderer darknessOverlay;  // a big black sprite in front of the camera
    [Range(0f, 1f)] public float nightDarkness = 0.7f; // 0 = bright day, 1 = pitch black
    public float fadeSpeed = 0.4f;          // how fast it gets dark / bright

    [Header("Message hooks (leave empty if you don't need them)")]
    public UnityEvent<int> onDayStart;    // passes the cycle number (1, 2, 3)
    public UnityEvent<int> onNightStart;
    public UnityEvent<int> onCycleEnd;

    // ---- Other scripts read these ----
    public int Cycle { get; private set; } = 1;
    public bool IsNight { get; private set; }
    public bool Finished { get; private set; }

    public float PhaseLength => IsNight ? nightLength : dayLength;
    public float TimeLeftInPhase => Mathf.Max(0f, PhaseLength - phaseTimer);
    public float PhaseProgress => Mathf.Clamp01(phaseTimer / PhaseLength);

    float phaseTimer;
    float darkness;
    bool started;

    void Update()
    {
        // Wait one frame first, so every other script finished starting up.
        if (!started) { started = true; BeginDay(1); return; }

        if (Finished) { FadeDarkness(); return; }

        phaseTimer += Time.deltaTime;
        FadeDarkness();

        if (phaseTimer >= PhaseLength)
        {
            if (!IsNight) BeginNight();
            else EndCycle();
        }
    }

    void FadeDarkness()
    {
        float target = IsNight ? nightDarkness : 0f;
        darkness = Mathf.MoveTowards(darkness, target, fadeSpeed * Time.deltaTime);

        if (darknessOverlay != null)
        {
            Color c = darknessOverlay.color;
            c.a = darkness;
            darknessOverlay.color = c;
        }
    }

    void BeginDay(int cycle)
    {
        Cycle = cycle;
        IsNight = false;
        phaseTimer = 0f;
        onDayStart.Invoke(cycle);
    }

    void BeginNight()
    {
        IsNight = true;
        phaseTimer = 0f;
        onNightStart.Invoke(Cycle);
    }

    void EndCycle()
    {
        onCycleEnd.Invoke(Cycle);
        if (Finished) return;

        if (Cycle >= totalCycles) StopClock();
        else BeginDay(Cycle + 1);
    }

    // GameManager calls this when the game is won or lost, so time freezes.
    public void StopClock() { Finished = true; }
}

