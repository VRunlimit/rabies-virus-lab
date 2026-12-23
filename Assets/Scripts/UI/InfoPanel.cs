using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InfoPanel : MonoBehaviour
{
    public GameObject panelRoot;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public Button closeButton;
    public Image accentBar;
    public TextMeshProUGUI kickerText;
    public Image badgeBackground;
    public Image badgeIcon;

    public event Action OnClosed;

    private CanvasGroup _group;

    private void Awake()
    {
        if (closeButton != null) closeButton.onClick.AddListener(OnCloseClicked);
        if (panelRoot != null)
        {
            _group = panelRoot.GetComponent<CanvasGroup>();
            if (_group == null) _group = panelRoot.AddComponent<CanvasGroup>();
            panelRoot.SetActive(false);
        }
    }

    private void Update()
    {
        if (panelRoot == null || !panelRoot.activeSelf) return;
        if (_group != null && _group.alpha < 1f)
            _group.alpha = Mathf.MoveTowards(_group.alpha, 1f, Time.unscaledDeltaTime * 7f);
        if (Input.GetKeyDown(KeyCode.Escape)) Hide();
    }

    private void OnCloseClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUiClick();
        Hide();
    }

    public void Show(HotspotData data, string kicker = null)
    {
        if (panelRoot == null || data == null) return;
        panelRoot.SetActive(true);
        if (_group != null) _group.alpha = 0f;
        if (titleText != null) titleText.text = data.title;
        if (descriptionText != null) descriptionText.text = data.description;
        if (accentBar != null) accentBar.color = data.accentColor;
        if (kickerText != null)
        {
            kickerText.text = string.IsNullOrEmpty(kicker) ? "ЧАСТЬ ВИРУСА" : kicker;
            Color c = data.accentColor;
            c.a = 1f;
            kickerText.color = c;
        }
        if (badgeIcon != null && data.icon != null) badgeIcon.sprite = data.icon;
        if (badgeBackground != null)
        {
            Color bg = data.accentColor;
            bg.a = 0.22f;
            badgeBackground.color = bg;
        }
    }

    public void Hide()
    {
        if (panelRoot == null || !panelRoot.activeSelf) return;
        panelRoot.SetActive(false);
        OnClosed?.Invoke();
    }
}
