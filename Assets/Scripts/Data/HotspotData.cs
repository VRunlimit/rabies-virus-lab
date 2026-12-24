using UnityEngine;

[CreateAssetMenu(fileName = "New Hotspot Data", menuName = "VirusLab/Hotspot Data")]
public class HotspotData : ScriptableObject
{
    public string title;
    public Color accentColor = Color.white;
    public Sprite icon;
    [TextArea(3, 10)] public string description;
    [TextArea(3, 10)] public string whatText;
    [TextArea(3, 10)] public string watchText;
}
