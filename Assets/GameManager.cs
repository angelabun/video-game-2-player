using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// ============================================================
// SCRIPT 6 of 6 - GameManager  (the referee)
// WHAT IT DOES: counts the items, knows which cycle we are in, and decides:
// keep playing, next cycle, YOU WON, or YOU LOST.
// Put this on ONE empty object called "GameManager" in the scene.
// ============================================================

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Wiring")]
    public DayNightCycle clock;
    public Text itemsText;      // shows "ITEMS 1 / 3"
    public Text messageText;    // shows "CYCLE 2 - DAY", "NIGHT 2 - RUN!"
    public GameObject endPanel; // a panel that covers the screen at the end (start hidden)
    public Text endText;        // the "YOU WIN" / "YOU LOSE" words

    [Header("Rules")]
    public int itemsNeededPerCycle = 3;

    public int ItemsThisCycle { get; private set; }
    public int TotalItems { get; private set; }
    public bool GameOver { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (endPanel != null) endPanel.SetActive(false);

        if (clock != null)
        {
            clock.onDayStart.AddListener(OnDayStart);
            clock.onNightStart.AddListener(OnNightStart);
            clock.onCycleEnd.AddListener(OnCycleEnd);
        }

        RefreshUI();
    }

    // ---------- clock messages ----------
    void OnDayStart(int cycle)
    {
        ItemsThisCycle = 0;
        ShowMessage("CYCLE " + cycle + " - DAY");
        RefreshUI();
    }

    void OnNightStart(int cycle)
    {
        ShowMessage("NIGHT " + cycle + " - RUN!");
        RefreshUI();
    }

    void OnCycleEnd(int cycle)
    {
        if (GameOver) return;

        if (ItemsThisCycle < itemsNeededPerCycle)
        {
            Lose("MISSED ITEMS IN CYCLE " + cycle);
            return;
        }

        if (cycle >= clock.totalCycles || TotalItems >= itemsNeededPerCycle * clock.totalCycles)
            Win();
    }

    // ---------- called by items and by the monster ----------
    public void CollectItem(int cycleNumber)
    {
        if (GameOver) return;
        if (clock != null && cycleNumber != clock.Cycle) return; // old cycle's items don't count

        ItemsThisCycle++;
        TotalItems++;
        RefreshUI();
    }

    public void PlayerCaught(string playerName)
    {
        if (GameOver) return;
        Lose(playerName + " WAS CAUGHT");
    }

    // ---------- endings ----------
    void Win() { Finish("YOU WIN!\nALL ITEMS FOUND"); }
    void Lose(string reason) { Finish("YOU LOSE\n" + reason); }

    void Finish(string words)
    {
        GameOver = true;

        if (clock != null) clock.StopClock();
        if (endPanel != null) endPanel.SetActive(true);
        if (endText != null) endText.text = words;

        ShowMessage("");
        Debug.Log(words);
    }

    // ---------- little helpers ----------
    void RefreshUI()
    {
        if (itemsText != null)
            itemsText.text = "ITEMS " + ItemsThisCycle + " / " + itemsNeededPerCycle;
    }

    void ShowMessage(string m)
    {
        if (messageText != null) messageText.text = m;
    }

    // Hook this to a "PLAY AGAIN" button if you make one.
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

