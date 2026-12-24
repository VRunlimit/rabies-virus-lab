using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ToggleStyle : MonoBehaviour
{
    public Toggle toggle;
    public Image background;
    public Image icon;
    public TextMeshProUGUI label;

    public Color backgroundNormal = new Color(0.10f, 0.145f, 0.21f, 0.95f);
    public Color backgroundActive = new Color(0.13f, 0.47f, 0.66f, 1f);
    public Color iconNormal = new Color(0.72f, 0.82f, 0.92f, 1f);
    public Color iconActive = Color.white;
    public Color labelNormal = new Color(0.82f, 0.88f, 0.96f, 1f);
    public Color labelActive = Color.white;

    private void OnEnable()
    {
        if (toggle != null)
        {
            toggle.onValueChanged.RemoveListener(OnToggleChanged);
            toggle.onValueChanged.AddListener(OnToggleChanged);
        }
        Apply();
    }

    private void OnDisable()
    {
        if (toggle != null) toggle.onValueChanged.RemoveListener(OnToggleChanged);
    }

    private void OnToggleChanged(bool state)
    {
        Apply();
    }

    private void Apply()
    {
        if (toggle == null) return;
        bool on = toggle.isOn;
        if (background != null) background.color = on ? backgroundActive : backgroundNormal;
        if (icon != null) icon.color = on ? iconActive : iconNormal;
        if (label != null) label.color = on ? labelActive : labelNormal;
    }
}
