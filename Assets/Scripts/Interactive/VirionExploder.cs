using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class VirionExploder : MonoBehaviour
{
    [System.Serializable]
    public class Part
    {
        public Transform target;
        public Vector3 offset;
        public float scale = 1f;
    }

    public Part[] parts;
    public float duration = 0.7f;

    public bool IsExploded { get; private set; }

    private Vector3[] _basePositions;
    private Vector3[] _baseScales;
    private float _progress;
    private Coroutine _routine;

    private void Awake()
    {
        CacheBase();
        Apply();
    }

    private void CacheBase()
    {
        if (parts == null) return;
        _basePositions = new Vector3[parts.Length];
        _baseScales = new Vector3[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] == null || parts[i].target == null) continue;
            _basePositions[i] = parts[i].target.localPosition;
            _baseScales[i] = parts[i].target.localScale;
        }
    }

    public void SetExploded(bool exploded, bool instant = false)
    {
        if (parts == null) return;
        if (_basePositions == null || _basePositions.Length != parts.Length) CacheBase();

        IsExploded = exploded;
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }

        float goal = exploded ? 1f : 0f;
        if (instant || !isActiveAndEnabled)
        {
            _progress = goal;
            Apply();
            return;
        }
        _routine = StartCoroutine(Animate(goal));
    }

    private IEnumerator Animate(float goal)
    {
        float from = _progress;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duration);
            _progress = Mathf.Lerp(from, goal, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t)));
            Apply();
            yield return null;
        }
        _progress = goal;
        Apply();
        _routine = null;
    }

    private void Apply()
    {
        if (parts == null || _basePositions == null) return;
        for (int i = 0; i < parts.Length; i++)
        {
            var part = parts[i];
            if (part == null || part.target == null) continue;
            part.target.localPosition = _basePositions[i] + part.offset * _progress;
            part.target.localScale = _baseScales[i] * Mathf.Lerp(1f, part.scale, _progress);
        }
    }
}
