using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    public GameObject statusRoot;
    public TextMeshProUGUI statusText;
    public Image[] stepDots;

    public Color dotActiveColor = new Color(0.42f, 0.95f, 0.68f, 1f);
    public Color dotIdleColor = new Color(0.15f, 0.27f, 0.24f, 1f);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ShowStatus(false);
    }

    public void SetStatus(string text, int step = -1)
    {
        if (statusText != null) statusText.text = text;
        UpdateDots(step);
        ShowStatus(true);
    }

    private void UpdateDots(int step)
    {
        if (stepDots == null) return;
        for (int i = 0; i < stepDots.Length; i++)
        {
            if (stepDots[i] == null) continue;
            stepDots[i].color = (step < 0 || i <= step) ? dotActiveColor : dotIdleColor;
        }
    }

    public void ShowStatus(bool show)
    {
        if (statusRoot != null) statusRoot.SetActive(show);
        else if (statusText != null) statusText.gameObject.SetActive(show);
    }
}
