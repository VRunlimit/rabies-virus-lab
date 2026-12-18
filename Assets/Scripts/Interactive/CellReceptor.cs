using UnityEngine;

public class CellReceptor : MonoBehaviour
{
    public Renderer receptorRenderer;
    public Color freeColor = Color.green;
    public Color occupiedColor = Color.red;

    public bool IsOccupied { get; private set; } = false;

    private MaterialPropertyBlock _block;
    private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");

    private void Start()
    {
        Apply(freeColor);
    }

    public void Occupy()
    {
        IsOccupied = true;
        Apply(occupiedColor);
    }

    public void Reset()
    {
        IsOccupied = false;
        Apply(freeColor);
    }

    private void Apply(Color c)
    {
        if (receptorRenderer == null) return;
        if (_block == null) _block = new MaterialPropertyBlock();
        receptorRenderer.GetPropertyBlock(_block);
        _block.SetColor(BaseColorID, c);
        receptorRenderer.SetPropertyBlock(_block);
    }
}
