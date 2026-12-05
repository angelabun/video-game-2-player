using UnityEngine;

// ============================================================
// SCRIPT 4 of 6 - Pickup
// WHAT IT DOES: when a player touches this item, the item vanishes
// and the counter goes up by one. Nothing else.
// Put this on EVERY item prefab. Set "Cycle Number" to 1, 2 or 3.
// ============================================================

public class Pickup : MonoBehaviour
{
    [Tooltip("Which cycle does this item belong to? 1, 2 or 3")]
    public int cycleNumber = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("Pickup: there is no GameManager in the scene!");
            return;
        }

        GameManager.Instance.CollectItem(cycleNumber);
        Destroy(gameObject);
    }
}

