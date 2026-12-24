using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InfoPanel : MonoBehaviour
{
    public GameObject panelRoot;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI section1Title;
    public TextMeshProUGUI section1Text;
    public TextMeshProUGUI section2Title;
    public TextMeshProUGUI section2Text;
    public TextMeshProUGUI hintText;
    public Button closeButton;
    public TextMeshProUGUI closeLabel;
    public Image accentBar;
    public TextMeshProUGUI kickerText;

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
        if (Input.anyKeyDown && Input.GetKeyDown(KeyCode.Escape)) Hide();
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
        bool isStage = !string.IsNullOrEmpty(kicker) && kicker.StartsWith("ЭТАП", StringComparison.OrdinalIgnoreCase);

        if (titleText != null) titleText.text = data.title;
        if (section1Title != null) section1Title.text = isStage ? "Что происходит" : "Простыми словами";
        if (section2Title != null) section2Title.text = isStage ? "На что смотреть" : "Почему это важно";
        string first = !string.IsNullOrEmpty(data.whatText) ? data.whatText : data.description;
        string second = data.watchText ?? "";
        if (section1Text != null) section1Text.text = first;
        if (section2Text != null) section2Text.text = second;

        if (accentBar != null) accentBar.color = data.accentColor;
        if (kickerText != null)
        {
            kickerText.text = string.IsNullOrEmpty(kicker) ? "ЧАСТЬ ВИРУСА" : kicker;
            Color c = data.accentColor;
            c.a = 1f;
            kickerText.color = c;
        }
        if (closeLabel != null) closeLabel.text = isStage ? "Продолжить  →" : "Понятно";
        if (hintText != null)
            hintText.text = isStage
                ? "Нажмите на объект, чтобы изучить его"
                : "Esc — закрыть · нажмите на другую часть вируса";
    }

    public void Hide()
    {
        if (panelRoot == null || !panelRoot.activeSelf) return;
        panelRoot.SetActive(false);
        OnClosed?.Invoke();
    }
}
