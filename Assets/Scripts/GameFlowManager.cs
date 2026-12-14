using UnityEngine;
using TMPro;

public class GameFlowManager : MonoBehaviour
{
    public GameObject startMenuPanel;
    public GameObject dialoguePanel;
    public GameObject gameplayUIPanel;
    public TextMeshProUGUI dialogueText;

    public Behaviour[] enableOnGameStart;

    [Header("Level Settings")]
    public bool skipStartMenu = false; // ✅ NEW

    [Header("Dialogue")]
    [TextArea]
    public string[] lines; // ✅ NOW EDITABLE PER LEVEL

    private int dialogueIndex = 0;

    void Start()
    {
        Debug.Log("GameFlowManager Start() ran");

        if (skipStartMenu)
        {
            // 🔥 Level 2 behavior
            if (startMenuPanel != null) startMenuPanel.SetActive(false);
            if (dialoguePanel != null) dialoguePanel.SetActive(true);
            if (gameplayUIPanel != null) gameplayUIPanel.SetActive(false);

            dialogueIndex = 0;
            ShowCurrentLine();

            Time.timeScale = 0f;
            SetGameplaySystems(false);
        }
        else
        {
            // 🔥 Level 1 behavior (original)
            if (startMenuPanel != null) startMenuPanel.SetActive(true);
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            if (gameplayUIPanel != null) gameplayUIPanel.SetActive(false);

            SetGameplaySystems(false);
            Time.timeScale = 0f;
        }
    }

    public void OnClickStart()
    {
        Debug.Log("START CLICKED");

        if (startMenuPanel != null) startMenuPanel.SetActive(false);

        dialogueIndex = 0;
        if (dialoguePanel != null) dialoguePanel.SetActive(true);

        ShowCurrentLine();
    }

    public void OnClickNext()
    {
        Debug.Log("NEXT CLICKED");

        dialogueIndex++;

        if (dialogueIndex >= lines.Length)
        {
            BeginGame();
            return;
        }

        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        if (dialogueText == null)
        {
            Debug.LogError("DialogueText is NOT assigned!");
            return;
        }

        if (lines.Length == 0)
        {
            Debug.LogError("No dialogue lines set!");
            return;
        }

        dialogueText.text = lines[dialogueIndex];
    }

    private void BeginGame()
    {
        Debug.Log("BEGIN GAME");

        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (gameplayUIPanel != null) gameplayUIPanel.SetActive(true);

        Time.timeScale = 1f;
        SetGameplaySystems(true);
    }

    private void SetGameplaySystems(bool enabled)
    {
        if (enableOnGameStart == null) return;

        foreach (var b in enableOnGameStart)
        {
            if (b != null) b.enabled = enabled;
        }
    }
}
