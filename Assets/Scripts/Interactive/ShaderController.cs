using System.Collections.Generic;
using UnityEngine;

public class ShaderController : MonoBehaviour
{
    [System.Serializable]
    public struct ShellPair
    {
        public Renderer renderer;
        public Material opaque;
        public Material xray;
    }

    public ShellPair[] shellRenderers;
    public Renderer[] sectionRenderers;
    public float sectionStart = -0.12f;
    public float sectionEnd = 0f;

    private static readonly int SectionEnabledID = Shader.PropertyToID("_SectionEnabled");
    private static readonly int SectionPosID = Shader.PropertyToID("_SectionPos");

    private MaterialPropertyBlock _block;
    private bool _xray;
    private bool _section;
    private float _sectionPos;

    public bool XRayEnabled => _xray;
    public bool SectionEnabled => _section;
    public float SectionPosition => _sectionPos;

    private void Awake()
    {
        _block = new MaterialPropertyBlock();
        _sectionPos = sectionStart;
        ApplyXRay();
        ApplySection();
    }

    public void SetXRay(bool enabled)
    {
        _xray = enabled;
        ApplyXRay();
    }

    public void SetSection(bool enabled)
    {
        _section = enabled;
        ApplySection();
    }

    public void SetSectionPosition(float position)
    {
        _sectionPos = position;
        ApplySection();
    }

    private void ApplyXRay()
    {
        if (shellRenderers == null) return;
        foreach (var pair in shellRenderers)
        {
            if (pair.renderer == null) continue;
            Material mat = (_xray && pair.xray != null) ? pair.xray : pair.opaque;
            if (mat != null) pair.renderer.sharedMaterial = mat;
        }
    }

    private void ApplySection()
    {
        if (sectionRenderers == null) return;
        if (_block == null) _block = new MaterialPropertyBlock();

        foreach (var r in sectionRenderers)
        {
            if (r == null) continue;
            r.GetPropertyBlock(_block);
            _block.SetFloat(SectionEnabledID, _section ? 1f : 0f);
            _block.SetFloat(SectionPosID, _sectionPos);
            r.SetPropertyBlock(_block);
        }
    }
}
