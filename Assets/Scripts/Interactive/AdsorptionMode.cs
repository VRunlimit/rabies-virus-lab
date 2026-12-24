using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class AdsorptionMode : MonoBehaviour
{
    public Transform virion;
    public Transform membraneRoot;
    public MeshFilter membraneMeshFilter;
    public Transform endosome;
    public Renderer spikesRenderer;
    public Transform[] contactGlows;
    public Transform capsidGroup;
    public CellReceptor[] receptors;
    public ShaderController view;
    public UIManager ui;
    public AudioClip stageClip;

    public InfoPanel infoPanel;
    public HotspotData[] stageInfos;
    public Button pauseButton;
    public TextMeshProUGUI pauseLabel;
    public Image pauseIcon;
    public Sprite pauseSprite;
    public Sprite resumeSprite;
    public Button stepButton;
    public Button restartButton;
    public OrbitCamera orbit;
    public Vector3 focusOffset = new Vector3(-0.22f, 0f, 0f);
    public float focusExtraDistance = 0.16f;

    public Vector3 virionNeutralPosition = new Vector3(0f, 0f, 0f);
    public Vector3 virionStartPosition = new Vector3(0.15f, 0f, 0f);
    public Vector3 virionContactPosition = new Vector3(-0.15f, 0f, 0f);
    public Vector3 virionEngulfedPosition = new Vector3(-0.175f, 0f, 0f);
    public Vector3 capsidExitOffset = new Vector3(-0.30f, 0f, 0f);

    public float dimpleRadius = 0.075f;
    public float dimpleDepth = 0.09f;
    public float dimpleGateMinX = -0.18f;

    public float approachDuration = 2.2f;
    public float receptorBindDelay = 0.35f;
    public float engulfDuration = 1.7f;
    public float acidDuration = 0.9f;
    public float releaseDuration = 2.2f;
    public float stagePause = 0.7f;

    public bool IsActive { get; private set; }
    public bool IsPaused { get; private set; }
    public int CurrentStep { get; private set; } = -1;

    private Coroutine _routine;
    private Vector3 _capsidBasePosition;
    private Vector3[] _receptorBasePositions;
    private float[] _receptorRadii;
    private Vector3[] _glowBasePositions;
    private Vector3[] _glowBaseScales;
    private Mesh _membraneMesh;
    private Vector3[] _membraneBaseVerts;
    private Vector3[] _membraneVerts;
    private float[] _membraneWeights;
    private Vector3 _endosomeBaseScale;
    private Renderer _endosomeRenderer;
    private MaterialPropertyBlock _block;
    private Transform _controlsRoot;

    private bool _infoOpen;
    private bool _resumeAfterInfo;
    private const string PauseText = "Пауза";
    private const string ResumeText = "Продолжить";

    private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");
    private static readonly int RimColorID = Shader.PropertyToID("_RimColor");
    private static readonly int EmissionID = Shader.PropertyToID("_Emission");

    private static readonly Color EndosomeBaseColor = new Color(0.42f, 0.70f, 0.95f, 0.16f);
    private static readonly Color EndosomeRimColor = new Color(0.80f, 0.95f, 1f, 0.9f);
    private static readonly Color EndosomeAcidColor = new Color(1.0f, 0.55f, 0.25f, 0.30f);
    private static readonly Color EndosomeAcidRimColor = new Color(1.0f, 0.8f, 0.55f, 1.0f);

    private void Awake()
    {
        _block = new MaterialPropertyBlock();
        if (capsidGroup != null) _capsidBasePosition = capsidGroup.localPosition;

        if (receptors != null)
        {
            _receptorBasePositions = new Vector3[receptors.Length];
            _receptorRadii = new float[receptors.Length];
            for (int i = 0; i < receptors.Length; i++)
            {
                Transform rt = receptors[i] != null ? receptors[i].transform : null;
                if (rt == null) continue;
                _receptorBasePositions[i] = rt.localPosition;
                _receptorRadii[i] = Mathf.Sqrt(rt.localPosition.y * rt.localPosition.y + rt.localPosition.z * rt.localPosition.z);
            }
        }

        if (contactGlows != null)
        {
            _glowBasePositions = new Vector3[contactGlows.Length];
            _glowBaseScales = new Vector3[contactGlows.Length];
            for (int i = 0; i < contactGlows.Length; i++)
            {
                if (contactGlows[i] == null) continue;
                _glowBasePositions[i] = contactGlows[i].localPosition;
                _glowBaseScales[i] = contactGlows[i].localScale;
                contactGlows[i].gameObject.SetActive(false);
            }
        }

        if (membraneMeshFilter != null && membraneMeshFilter.sharedMesh != null)
        {
            _membraneMesh = Instantiate(membraneMeshFilter.sharedMesh);
            _membraneMesh.name = "MembraneRuntime";
            membraneMeshFilter.sharedMesh = _membraneMesh;
            _membraneBaseVerts = _membraneMesh.vertices;
            _membraneVerts = new Vector3[_membraneBaseVerts.Length];
            System.Array.Copy(_membraneBaseVerts, _membraneVerts, _membraneBaseVerts.Length);
            _membraneWeights = new float[_membraneBaseVerts.Length];
            float gateRange = Mathf.Max(0.001f, -dimpleGateMinX);
            for (int i = 0; i < _membraneBaseVerts.Length; i++)
            {
                Vector3 b = _membraneBaseVerts[i];
                float d = Mathf.Sqrt(b.y * b.y + b.z * b.z);
                float gate = Mathf.Clamp01((b.x - dimpleGateMinX) / gateRange);
                _membraneWeights[i] = DimpleWeight(d) * gate;
            }
        }

        if (endosome != null)
        {
            _endosomeBaseScale = endosome.localScale;
            _endosomeRenderer = endosome.GetComponent<Renderer>();
        }

        _controlsRoot = pauseButton != null ? pauseButton.transform.parent : null;
        if (pauseButton != null) pauseButton.onClick.AddListener(TogglePause);
        if (stepButton != null) stepButton.onClick.AddListener(OpenStepInfo);
        if (restartButton != null) restartButton.onClick.AddListener(Restart);
        if (infoPanel != null) infoPanel.OnClosed += HandleInfoClosed;
        UpdatePauseLabel();
    }

    private void OnDestroy()
    {
        if (pauseButton != null) pauseButton.onClick.RemoveListener(TogglePause);
        if (stepButton != null) stepButton.onClick.RemoveListener(OpenStepInfo);
        if (restartButton != null) restartButton.onClick.RemoveListener(Restart);
        if (infoPanel != null) infoPanel.OnClosed -= HandleInfoClosed;
    }

    public void SetActive(bool active)
    {
        if (active == IsActive && _routine != null) return;

        IsActive = active;
        SetControlsVisible(active && !_infoOpen);
        if (active)
        {
            SetPaused(false);
            if (orbit != null) orbit.SetFocus(focusOffset, focusExtraDistance);
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(RunRoutine());
        }
        else
        {
            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }
            if (_infoOpen && infoPanel != null)
            {
                _infoOpen = false;
                infoPanel.Hide();
            }
            _infoOpen = false;
            _resumeAfterInfo = false;
            ResetNow();
        }
    }

    private void SetControlsVisible(bool visible)
    {
        if (_controlsRoot == null) return;
        if (_controlsRoot.gameObject.activeSelf != visible) _controlsRoot.gameObject.SetActive(visible);
    }

    public void TogglePause()
    {
        if (!IsActive) return;
        ClearUiSelection();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUiClick();
        SetPaused(!IsPaused);
    }

    private static void ClearUiSelection()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    public void Restart()
    {
        if (!IsActive) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUiClick();
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }
        if (_infoOpen && infoPanel != null) infoPanel.Hide();
        _infoOpen = false;
        _resumeAfterInfo = false;
        SetPaused(false);
        if (orbit != null) orbit.SetFocus(focusOffset, focusExtraDistance);
        _routine = StartCoroutine(RunRoutine());
    }

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
        UpdatePauseLabel();
    }

    private void UpdatePauseLabel()
    {
        if (pauseLabel != null) pauseLabel.text = IsPaused ? ResumeText : PauseText;
        if (pauseIcon != null)
        {
            Sprite sprite = IsPaused ? resumeSprite : pauseSprite;
            if (sprite != null && pauseIcon.sprite != sprite) pauseIcon.sprite = sprite;
        }
        SetControlsVisible(IsActive && !_infoOpen);
    }

    public void OpenStepInfo()
    {
        if (!IsActive) return;
        if (infoPanel == null || stageInfos == null) return;
        int step = CurrentStep;
        if (step < 0 || step >= stageInfos.Length || stageInfos[step] == null) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUiClick();
        if (!IsPaused)
        {
            _resumeAfterInfo = true;
            SetPaused(true);
        }
        else
        {
            _resumeAfterInfo = false;
        }
        _infoOpen = true;
        ClearUiSelection();
        infoPanel.Show(stageInfos[step], "ЭТАП " + (step + 1) + " ИЗ " + stageInfos.Length);
        SetControlsVisible(false);
    }

    private void HandleInfoClosed()
    {
        if (!_infoOpen) return;
        _infoOpen = false;
        if (IsActive) SetControlsVisible(true);
        if (_resumeAfterInfo && IsActive)
        {
            _resumeAfterInfo = false;
            SetPaused(false);
        }
    }

    private void Update()
    {
        if (!IsActive || _infoOpen) return;
        if (!Input.anyKeyDown) return;
        if (Input.GetKeyDown(KeyCode.Space)) TogglePause();
    }

    private IEnumerator WaitPauseable(float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            if (!IsPaused) t += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator RunRoutine()
    {
        ResetAll(false);
        if (membraneRoot != null) membraneRoot.gameObject.SetActive(true);
        if (ui != null) ui.ShowStatus(true);
        if (orbit != null) orbit.SetFocus(focusOffset, focusExtraDistance);
        SetControlsVisible(true);

        SetStatus("1 из 6 · Вирус подплывает к нервной клетке", 0);
        if (virion != null)
        {
            virion.localPosition = virionStartPosition;
            virion.localRotation = Quaternion.identity;
            float t = 0f;
            while (t < 1f)
            {
                if (!IsPaused) t += Time.deltaTime / Mathf.Max(0.01f, approachDuration);
                float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
                virion.localPosition = Vector3.Lerp(virionStartPosition, virionContactPosition, s);
                virion.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin((1f - s) * 9f) * 1.4f * (1f - s));
                yield return null;
            }
            virion.localPosition = virionContactPosition;
            virion.localRotation = Quaternion.identity;
        }
        yield return WaitPauseable(stagePause);

        SetStatus("2 из 6 · Вирус касается клетки и задерживается на ней", 1);
        yield return WaitPauseable(0.9f);

        int count = receptors != null ? receptors.Length : 0;
        for (int i = 0; i < count; i++)
        {
            SetStatus("3 из 6 · Шипы вируса цепляются за рецепторы клетки — " + (i + 1) + " из " + count, 2);
            if (receptors[i] != null) receptors[i].Occupy();
            Transform glow = (contactGlows != null && i < contactGlows.Length) ? contactGlows[i] : null;
            if (glow != null) glow.gameObject.SetActive(true);
            float bt = 0f;
            while (bt < 1f)
            {
                if (!IsPaused) bt += Time.deltaTime / Mathf.Max(0.01f, receptorBindDelay);
                float pulse = 0.5f + 0.5f * Mathf.Sin(Mathf.Clamp01(bt) * Mathf.PI);
                SetSpikesEmission(new Color(0.10f, 0.32f, 0.24f, 1f) * (0.35f + 0.65f * pulse));
                if (glow != null && _glowBaseScales != null && i < _glowBaseScales.Length)
                {
                    float pop = 1f + 0.5f * Mathf.Sin(Mathf.Clamp01(bt) * Mathf.PI);
                    glow.localScale = _glowBaseScales[i] * Mathf.Lerp(0.25f, pop, Mathf.Clamp01(bt * 3f));
                }
                yield return null;
            }
            if (glow != null && _glowBaseScales != null && i < _glowBaseScales.Length) glow.localScale = _glowBaseScales[i];
        }
        SetSpikesEmission(Color.black);
        yield return WaitPauseable(stagePause);

        SetStatus("4 из 6 · Клетка обволакивает вирус — он оказывается в пузырьке", 3);
        float et = 0f;
        while (et < 1f)
        {
            if (!IsPaused) et += Time.deltaTime / Mathf.Max(0.01f, engulfDuration);
            float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(et));
            ApplyDimple(dimpleDepth * s);
            if (virion != null) virion.localPosition = Vector3.Lerp(virionContactPosition, virionEngulfedPosition, s);
            SetEndosome(s * (1f + 0.12f * Mathf.Sin(s * Mathf.PI)), 0f);
            SetSpikesEmission(new Color(0.06f, 0.20f, 0.16f, 1f) * (0.45f + 0.55f * Mathf.Sin(et * Mathf.PI * 4f)));
            yield return null;
        }
        ApplyDimple(dimpleDepth);
        if (virion != null) virion.localPosition = virionEngulfedPosition;
        SetEndosome(1f, 0f);
        SetSpikesEmission(Color.black);
        HideGlows();
        yield return WaitPauseable(stagePause);

        SetStatus("5 из 6 · В пузырьке становится кисло — оболочки сливаются", 4);
        if (view != null) view.SetXRay(true);
        float at = 0f;
        while (at < 1f)
        {
            if (!IsPaused) at += Time.deltaTime / Mathf.Max(0.01f, acidDuration);
            float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(at));
            SetEndosome(1f + 0.025f * Mathf.Sin(at * Mathf.PI * 6f), s);
            float pulse = 0.55f + 0.45f * Mathf.Sin(at * Mathf.PI * 5f);
            SetSpikesEmission(Color.Lerp(new Color(0.30f, 0.12f, 0.02f, 1f), new Color(0.62f, 0.26f, 0.03f, 1f), s) * pulse);
            yield return null;
        }
        SetSpikesEmission(Color.black);
        yield return WaitPauseable(stagePause);

        SetStatus("6 из 6 · Спираль РНК выходит в клетку", 5);
        if (capsidGroup != null)
        {
            Vector3 from = _capsidBasePosition;
            Vector3 to = _capsidBasePosition + capsidExitOffset;
            float t = 0f;
            while (t < 1f)
            {
                if (!IsPaused) t += Time.deltaTime / Mathf.Max(0.01f, releaseDuration);
                float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
                capsidGroup.localPosition = Vector3.Lerp(from, to, s);
                yield return null;
            }
            capsidGroup.localPosition = to;
        }

        SetStatus("Готово! Вирус проник в клетку — дальше он двинется по нервам к мозгу", 5);
        _routine = null;
    }

    private void ResetAll(bool hideMembrane)
    {
        ApplyDimple(0f);
        if (virion != null)
        {
            virion.localPosition = virionNeutralPosition;
            virion.localRotation = Quaternion.identity;
        }
        if (capsidGroup != null) capsidGroup.localPosition = _capsidBasePosition;
        if (receptors != null)
        {
            foreach (var r in receptors)
                if (r != null) r.Reset();
        }
        SetSpikesEmission(Color.black);
        SetEndosome(0f, 0f);
        HideGlows();
        if (hideMembrane && membraneRoot != null) membraneRoot.gameObject.SetActive(false);
    }

    private void HideGlows()
    {
        if (contactGlows == null) return;
        for (int i = 0; i < contactGlows.Length; i++)
        {
            if (contactGlows[i] == null) continue;
            if (_glowBaseScales != null && i < _glowBaseScales.Length) contactGlows[i].localScale = _glowBaseScales[i];
            contactGlows[i].gameObject.SetActive(false);
        }
    }

    private void ResetNow()
    {
        SetPaused(false);
        ResetAll(true);
        if (view != null) view.SetXRay(false);
        if (ui != null) ui.ShowStatus(false);
        if (orbit != null) orbit.ClearFocus();
        CurrentStep = -1;
    }

    private float DimpleWeight(float d)
    {
        if (d >= dimpleRadius) return 0f;
        return 0.5f * (1f + Mathf.Cos(Mathf.PI * d / dimpleRadius));
    }

    private void ApplyDimple(float depth)
    {
        if (_membraneMesh != null && _membraneBaseVerts != null && _membraneWeights != null)
        {
            for (int i = 0; i < _membraneBaseVerts.Length; i++)
            {
                Vector3 b = _membraneBaseVerts[i];
                _membraneVerts[i] = new Vector3(b.x - depth * _membraneWeights[i], b.y, b.z);
            }
            _membraneMesh.vertices = _membraneVerts;
            _membraneMesh.RecalculateBounds();
        }

        if (receptors != null && _receptorBasePositions != null)
        {
            for (int i = 0; i < receptors.Length; i++)
            {
                if (receptors[i] == null) continue;
                Vector3 p = _receptorBasePositions[i];
                p.x -= depth * DimpleWeight(_receptorRadii[i]);
                receptors[i].transform.localPosition = p;
            }
        }

        if (contactGlows != null && _glowBasePositions != null)
        {
            for (int i = 0; i < contactGlows.Length; i++)
            {
                if (contactGlows[i] == null || i >= _glowBasePositions.Length) continue;
                Vector3 gp = _glowBasePositions[i];
                float gd = Mathf.Sqrt(gp.y * gp.y + gp.z * gp.z);
                gp.x -= depth * DimpleWeight(gd);
                contactGlows[i].localPosition = gp;
            }
        }
    }

    private void SetEndosome(float k, float acid)
    {
        if (endosome == null) return;
        bool visible = k > 0.001f;
        if (endosome.gameObject.activeSelf != visible) endosome.gameObject.SetActive(visible);
        if (!visible) return;
        endosome.localScale = _endosomeBaseScale * k;
        if (_endosomeRenderer != null)
        {
            _endosomeRenderer.GetPropertyBlock(_block);
            _block.SetColor(BaseColorID, Color.Lerp(EndosomeBaseColor, EndosomeAcidColor, acid));
            _block.SetColor(RimColorID, Color.Lerp(EndosomeRimColor, EndosomeAcidRimColor, acid));
            _endosomeRenderer.SetPropertyBlock(_block);
        }
    }

    private void SetSpikesEmission(Color color)
    {
        if (spikesRenderer == null) return;
        spikesRenderer.GetPropertyBlock(_block);
        _block.SetColor(EmissionID, color);
        spikesRenderer.SetPropertyBlock(_block);
    }

    private void SetStatus(string text, int step = -1)
    {
        if (step >= 0) CurrentStep = step;
        if (ui != null) ui.SetStatus(text, step);
        if (stageClip != null && AudioManager.Instance != null) AudioManager.Instance.PlaySfx(stageClip);
    }
}

