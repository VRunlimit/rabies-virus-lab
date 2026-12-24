using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PartInteractor : MonoBehaviour
{
    public Camera cam;
    public InfoPanel infoPanel;
    public ShaderController view;
    public AdsorptionMode adsorption;
    public float maxClickDistance = 3f;
    public Color hoverEmission = new Color(0.22f, 0.45f, 0.55f, 1f);

    private static readonly List<RaycastResult> UiHits = new List<RaycastResult>(16);
    private static readonly RaycastHit[] HitBuffer = new RaycastHit[32];
    private MaterialPropertyBlock _block;
    private PointerEventData _pointerData;
    private PartInfo _hovered;
    private PartInfo _pressedPart;
    private Vector3 _pressPosition;
    private Vector3 _lastPointerPosition = new Vector3(-10000f, -10000f, 0f);
    private bool _wasModeBlocked;
    private bool _lastXRay;
    private bool _lastSection;
    private float _lastSectionPos = float.NaN;

    private static readonly int EmissionID = Shader.PropertyToID("_Emission");

    private void Awake()
    {
        _block = new MaterialPropertyBlock();
        Physics.queriesHitBackfaces = true;
    }

    private void OnDisable()
    {
        SetHighlight(_hovered, false);
        _hovered = null;
        _pressedPart = null;
    }

    private void Update()
    {
        if (cam == null) cam = Camera.main != null ? Camera.main : FindFirstObjectByType<Camera>();
        if (cam == null) return;

        bool canInteract = InteractionManager.Instance == null || InteractionManager.Instance.CanInteract;
        bool modeBlocked = !canInteract || (adsorption != null && adsorption.IsActive);
        if (modeBlocked)
        {
            if (_hovered != null) SetHighlight(_hovered, false);
            _hovered = null;
            _pressedPart = null;
            _wasModeBlocked = true;
            return;
        }

        Vector3 mousePos = Input.mousePosition;
        bool pointerMoved = (mousePos - _lastPointerPosition).sqrMagnitude > 0.01f;
        bool lmbDown = Input.GetMouseButtonDown(0);
        bool lmbUp = Input.GetMouseButtonUp(0);
        bool pointerHeld = Input.GetMouseButton(0) || Input.GetMouseButton(1);
        bool scrolled = Mathf.Abs(Input.mouseScrollDelta.y) > 0.001f;
        bool viewChanged = false;
        if (view != null)
        {
            viewChanged = view.XRayEnabled != _lastXRay ||
                          view.SectionEnabled != _lastSection ||
                          (view.SectionEnabled && Mathf.Abs(view.SectionPosition - _lastSectionPos) > 0.002f);
        }
        bool shouldRefresh = pointerMoved || lmbDown || lmbUp || pointerHeld || scrolled || viewChanged ||
                             _wasModeBlocked || Input.anyKeyDown;
        if (!shouldRefresh) return;

        _lastPointerPosition = mousePos;
        _wasModeBlocked = false;
        if (view != null)
        {
            _lastXRay = view.XRayEnabled;
            _lastSection = view.SectionEnabled;
            _lastSectionPos = view.SectionPosition;
        }

        bool overUI = IsPointerOverUI(mousePos);
        PartInfo hit = overUI ? null : RaycastPart(mousePos);
        if (hit != _hovered)
        {
            SetHighlight(_hovered, false);
            _hovered = hit;
            SetHighlight(_hovered, true);
        }

        if (!overUI && lmbDown)
        {
            _pressedPart = hit;
            _pressPosition = mousePos;
        }

        if (lmbUp && _pressedPart != null)
        {
            PartInfo current = overUI ? null : hit;
            if (current == _pressedPart && (mousePos - _pressPosition).sqrMagnitude < 100f)
            {
                if (infoPanel != null && _pressedPart.data != null)
                {
                    infoPanel.Show(_pressedPart.data);
                    if (AudioManager.Instance != null) AudioManager.Instance.PlayUiClick();
                }
            }
            _pressedPart = null;
        }
    }

    private PartInfo RaycastPart(Vector3 screenPosition)
    {
        Ray ray = cam.ScreenPointToRay(screenPosition);
        int count = Physics.RaycastNonAlloc(ray, HitBuffer, maxClickDistance);
        if (count == 0) return null;

        PartInfo best = null;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            RaycastHit h = HitBuffer[i];
            if (h.distance >= bestDistance) continue;
            PartInfo part = h.collider.GetComponentInParent<PartInfo>();
            if (part == null) continue;

            if (view != null && view.XRayEnabled && part.transparentInXRay) continue;

            if (view != null && view.SectionEnabled)
            {
                Vector3 local = part.transform.InverseTransformPoint(h.point);
                if (local.z < view.SectionPosition) continue;
            }

            best = part;
            bestDistance = h.distance;
        }
        return best;
    }

    private void SetHighlight(PartInfo part, bool on)
    {
        if (part == null || part.renderers == null) return;
        foreach (Renderer r in part.renderers)
        {
            if (r == null) continue;
            r.GetPropertyBlock(_block);
            _block.SetColor(EmissionID, on ? hoverEmission : Color.black);
            r.SetPropertyBlock(_block);
        }
    }

    private bool IsPointerOverUI(Vector3 screenPosition)
    {
        if (EventSystem.current == null) return false;
        if (_pointerData == null) _pointerData = new PointerEventData(EventSystem.current);
        _pointerData.position = screenPosition;
        UiHits.Clear();
        EventSystem.current.RaycastAll(_pointerData, UiHits);
        return UiHits.Count > 0;
    }
}
