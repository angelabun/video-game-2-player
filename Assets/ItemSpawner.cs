using System.Collections.Generic;
using UnityEngine;

// ============================================================
// SCRIPT 3 of 6 - ItemSpawner  (your Rule Book, in code)
// WHAT IT DOES: drops the right items at the right moments.
//   Cycle 1 -> all 3 items at the start of the day (they stay all night)
//   Cycle 2 -> 2 items at the start of the day, 1 (the ticket) a few seconds before night
//   Cycle 3 -> 2 items at the start of the day, 1 (the toy) at midnight
// It also removes any leftover items when the next cycle starts.
// ============================================================

public class ItemSpawner : MonoBehaviour
{
    [Header("Clock in the scene")]
    public DayNightCycle clock;

    [Header("Where items can appear (drag empty objects here)")]
    public Transform[] spawnPoints;

    [Header("Cycle 1 - all 3 appear at the start of the day")]
    public GameObject[] cycle1Items;

    [Header("Cycle 2 - 2 appear at the start of the day")]
    public GameObject[] cycle2EarlyItems;
    [Header("Cycle 2 - the movie ticket, late in the day")]
    public GameObject cycle2LateItem;
    public float cycle2LateLeadTime = 5f;   // seconds BEFORE night it appears

    [Header("Cycle 3 - 2 appear at the start of the day")]
    public GameObject[] cycle3EarlyItems;
    [Header("Cycle 3 - the toy, in the middle of the night")]
    public GameObject cycle3LateItem;
    [Range(0f, 1f)] public float cycle3LateAtNightProgress = 0.5f; // 0.5 = midnight

    readonly List<GameObject> aliveItems = new List<GameObject>();
    int lastCycle = -1;
    bool spawnedEarly;
    bool spawnedLate;

    void Update()
    {
        if (clock == null) return;
        if (GameManager.Instance != null && GameManager.Instance.GameOver) return;

        // New cycle? Clean up the old cycle's leftovers.
        if (clock.Cycle != lastCycle)
        {
            ClearItems();
            lastCycle = clock.Cycle;
            spawnedEarly = false;
            spawnedLate = false;
        }

        if (clock.Cycle < 1 || clock.Cycle > clock.totalCycles) return;

        // ---- First wave: at the start of the day ----
        if (!spawnedEarly && !clock.IsNight)
        {
            if (clock.Cycle == 1)      SpawnWave(cycle1Items);
            else if (clock.Cycle == 2) SpawnWave(cycle2EarlyItems);
            else if (clock.Cycle == 3) SpawnWave(cycle3EarlyItems);
            spawnedEarly = true;
        }

        // ---- Cycle 2: ticket appears just before night falls ----
        if (clock.Cycle == 2 && !spawnedLate && !clock.IsNight
            && clock.TimeLeftInPhase <= cycle2LateLeadTime)
        {
            Spawn(cycle2LateItem);
            spawnedLate = true;
        }

        // ---- Cycle 3: toy appears in the middle of the night ----
        if (clock.Cycle == 3 && !spawnedLate && clock.IsNight
            && clock.PhaseProgress >= cycle3LateAtNightProgress)
        {
            Spawn(cycle3LateItem);
            spawnedLate = true;
        }
    }

    void SpawnWave(GameObject[] items)
    {
        if (items == null) return;
        foreach (GameObject item in items) Spawn(item);
    }

    void Spawn(GameObject prefab)
    {
        if (prefab == null) return;

        Vector3 pos = transform.position;
        if (spawnPoints != null && spawnPoints.Length > 0)
            pos = spawnPoints[Random.Range(0, spawnPoints.Length)].position;

        GameObject go = Instantiate(prefab, pos, Quaternion.identity);
        aliveItems.Add(go);
    }

    void ClearItems()
    {
        foreach (GameObject go in aliveItems)
            if (go != null) Destroy(go);
        aliveItems.Clear();
    }
}

