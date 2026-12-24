using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LabController : MonoBehaviour
{
    public ShaderController view;
    public VirionExploder exploder;
    public AdsorptionMode adsorption;

    public Toggle toggleInspect;
    public Toggle toggleXRay;
    public Toggle toggleSection;
    public Toggle toggleExplode;
    public Toggle toggleAdsorption;

    public float sectionCutPosition = 0f;
    public float sectionAnimationDuration = 0.8f;

    private Coroutine _sectionRoutine;
    private float _currentSectionPos;
    private bool _initialized;

    private void Start()
    {
        _currentSectionPos = view != null ? view.sectionStart : -0.12f;

        if (view != null)
        {
            view.SetXRay(false);
            view.SetSection(false);
            view.SetSectionPosition(_currentSectionPos);
        }
        if (exploder != null) exploder.SetExploded(false, true);
        if (adsorption != null) adsorption.SetActive(false);

        ResetToggle(toggleInspect, true);
        ResetToggle(toggleXRay, false);
        ResetToggle(toggleSection, false);
        ResetToggle(toggleExplode, false);
        ResetToggle(toggleAdsorption, false);

        if (toggleInspect != null) toggleInspect.onValueChanged.AddListener(OnInspectChanged);
        if (toggleXRay != null) toggleXRay.onValueChanged.AddListener(OnXRayChanged);
        if (toggleSection != null) toggleSection.onValueChanged.AddListener(OnSectionChanged);
        if (toggleExplode != null) toggleExplode.onValueChanged.AddListener(OnExplodeChanged);
        if (toggleAdsorption != null) toggleAdsorption.onValueChanged.AddListener(OnAdsorptionChanged);

        _initialized = true;
    }

    private void Update()
    {
        if (!_initialized) return;
        if (!Input.anyKeyDown) return;
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            if (toggleInspect != null && !toggleInspect.isOn) toggleInspect.isOn = true;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) Switch(toggleXRay);
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) Switch(toggleSection);
        else if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4)) Switch(toggleAdsorption);
        else if (Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5)) Switch(toggleExplode);
    }

    private static void Switch(Toggle toggle)
    {
        if (toggle != null) toggle.isOn = !toggle.isOn;
    }

    private static void ResetToggle(Toggle toggle, bool state)
    {
        if (toggle == null) return;
        if (toggle.isOn != state) toggle.SetIsOnWithoutNotify(state);
        else
        {
            toggle.SetIsOnWithoutNotify(!state);
            toggle.SetIsOnWithoutNotify(state);
        }
    }

    private bool AnyEffectActive()
    {
        return (toggleXRay != null && toggleXRay.isOn) ||
               (toggleSection != null && toggleSection.isOn) ||
               (toggleExplode != null && toggleExplode.isOn) ||
               (toggleAdsorption != null && toggleAdsorption.isOn);
    }

    private void SyncInspect()
    {
        if (toggleInspect == null) return;
        bool shouldBeOn = !AnyEffectActive();
        if (toggleInspect.isOn != shouldBeOn) toggleInspect.SetIsOnWithoutNotify(shouldBeOn);
    }

    private void OnInspectChanged(bool enabled)
    {
        if (!_initialized) return;
        if (enabled)
        {
            ShutdownEffects();
        }
        else if (!AnyEffectActive())
        {
            ResetToggle(toggleInspect, true);
        }
    }

    private void ShutdownEffects()
    {
        if (toggleXRay != null && toggleXRay.isOn)
        {
            toggleXRay.SetIsOnWithoutNotify(false);
            if (view != null) view.SetXRay(false);
        }
        if (toggleSection != null && toggleSection.isOn)
        {
            toggleSection.SetIsOnWithoutNotify(false);
            StopSectionImmediately();
        }
        if (toggleExplode != null && toggleExplode.isOn)
        {
            toggleExplode.SetIsOnWithoutNotify(false);
            if (exploder != null) exploder.SetExploded(false);
        }
        if (toggleAdsorption != null && toggleAdsorption.isOn)
        {
            toggleAdsorption.SetIsOnWithoutNotify(false);
            if (adsorption != null) adsorption.SetActive(false);
        }
    }

    private void StopSectionImmediately()
    {
        if (_sectionRoutine != null)
        {
            StopCoroutine(_sectionRoutine);
            _sectionRoutine = null;
        }
        if (view != null)
        {
            view.SetSection(false);
            _currentSectionPos = view.sectionStart;
            view.SetSectionPosition(_currentSectionPos);
        }
    }

    private void OnXRayChanged(bool enabled)
    {
        if (!_initialized) return;
        if (enabled) DisableAdsorption();
        if (view != null) view.SetXRay(enabled);
        SyncInspect();
    }

    private void OnSectionChanged(bool enabled)
    {
        if (!_initialized || view == null) return;
        if (enabled) DisableAdsorption();
        if (_sectionRoutine != null) StopCoroutine(_sectionRoutine);
        _sectionRoutine = StartCoroutine(AnimateSection(enabled));
        SyncInspect();
    }

    private void DisableAdsorption()
    {
        if (toggleAdsorption != null && toggleAdsorption.isOn)
        {
            toggleAdsorption.SetIsOnWithoutNotify(false);
            if (adsorption != null) adsorption.SetActive(false);
        }
    }

    private IEnumerator AnimateSection(bool opening)
    {
        float from = _currentSectionPos;
        float to = opening ? sectionCutPosition : view.sectionStart;

        if (opening) view.SetSection(true);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, sectionAnimationDuration);
            float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
            _currentSectionPos = Mathf.Lerp(from, to, s);
            view.SetSectionPosition(_currentSectionPos);
            yield return null;
        }

        _currentSectionPos = to;
        view.SetSectionPosition(to);
        if (!opening) view.SetSection(false);
        _sectionRoutine = null;
    }

    private void OnExplodeChanged(bool enabled)
    {
        if (!_initialized) return;
        if (enabled && toggleAdsorption != null && toggleAdsorption.isOn)
        {
            toggleAdsorption.SetIsOnWithoutNotify(false);
            if (adsorption != null) adsorption.SetActive(false);
        }
        if (exploder != null) exploder.SetExploded(enabled);
        SyncInspect();
    }

    private void OnAdsorptionChanged(bool enabled)
    {
        if (!_initialized) return;

        if (enabled)
        {
            if (toggleExplode != null && toggleExplode.isOn)
            {
                toggleExplode.SetIsOnWithoutNotify(false);
                if (exploder != null) exploder.SetExploded(false);
            }
            if (toggleXRay != null && toggleXRay.isOn)
            {
                toggleXRay.SetIsOnWithoutNotify(false);
                if (view != null) view.SetXRay(false);
            }
            if (toggleSection != null && toggleSection.isOn)
            {
                toggleSection.SetIsOnWithoutNotify(false);
                StopSectionImmediately();
            }
        }

        if (adsorption != null) adsorption.SetActive(enabled);
        SyncInspect();
    }
}
