using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public CameraIntroFly cameraIntro;
    public OrbitCamera playerCamera;
    public DoctorNarrator doctorNarrator;
    public GameObject toolPanel;
    public TextMeshProUGUI introHint;
    public CanvasGroup fadeOverlay;

    private bool _introActive;

    private void Start()
    {
        _introActive = true;

        if (InteractionManager.Instance != null) InteractionManager.Instance.SetInteractionState(false);
        if (playerCamera != null) playerCamera.enabled = false;
        if (toolPanel != null) toolPanel.SetActive(false);

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 1f;
            StartCoroutine(FadeRoutine());
        }

        if (introHint != null)
        {
            introHint.text = "ПРОБЕЛ / ESC / клик — пропустить вступление";
            introHint.gameObject.SetActive(true);
        }

        if (cameraIntro != null)
        {
            cameraIntro.OnCompleted += HandleIntroComplete;
            cameraIntro.Play();
        }
        else
        {
            HandleIntroComplete();
        }
    }

    private IEnumerator FadeRoutine()
    {
        float d = 0.8f;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / d;
            fadeOverlay.alpha = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
            yield return null;
        }
        fadeOverlay.alpha = 0f;
        fadeOverlay.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!_introActive)
        {
            if (Input.anyKeyDown && Input.GetKeyDown(KeyCode.F)) Screen.fullScreen = !Screen.fullScreen;
            return;
        }
        if (!Input.anyKeyDown && !Input.GetMouseButtonDown(0)) return;
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape) ||
            Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
        {
            SkipIntro();
        }
    }

    public void SkipIntro()
    {
        if (!_introActive) return;

        if (cameraIntro != null)
        {
            cameraIntro.OnCompleted -= HandleIntroComplete;
            cameraIntro.Stop();
        }
        if (doctorNarrator != null)
        {
            doctorNarrator.OnNarrationCompleted -= HandleNarrationComplete;
            doctorNarrator.Stop();
        }

        _introActive = false;
        HandleNarrationComplete();
    }

    private void HandleIntroComplete()
    {
        if (!_introActive) return;
        if (cameraIntro != null) cameraIntro.OnCompleted -= HandleIntroComplete;

        if (doctorNarrator != null)
        {
            doctorNarrator.OnNarrationCompleted += HandleNarrationComplete;
            doctorNarrator.PlayIntro();
        }
        else
        {
            HandleNarrationComplete();
        }
    }

    private void HandleNarrationComplete()
    {
        if (doctorNarrator != null) doctorNarrator.OnNarrationCompleted -= HandleNarrationComplete;
        _introActive = false;

        if (InteractionManager.Instance != null) InteractionManager.Instance.SetInteractionState(true);
        if (playerCamera != null) playerCamera.enabled = true;
        if (toolPanel != null) toolPanel.SetActive(true);
        if (introHint != null) introHint.gameObject.SetActive(false);

        Debug.Log("[GameManager] Интерактив включён.");
    }
}
