using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class AdaptivePerformance : MonoBehaviour
{
    private struct QualityState
    {
        public float scale;
        public bool post;

        public QualityState(float scale, bool post)
        {
            this.scale = scale;
            this.post = post;
        }
    }

    // Quality ladder from best to worst: the last step also disables post-processing.
    private static readonly QualityState[] States =
    {
        new QualityState(1.00f, true),
        new QualityState(0.85f, true),
        new QualityState(0.72f, true),
        new QualityState(0.60f, true),
        new QualityState(0.50f, true),
        new QualityState(0.50f, false),
        new QualityState(0.42f, false),
        new QualityState(0.35f, false)
    };

    private const int StartState = 1;
    private const float SampleWindow = 1.2f;
    private const float Warmup = 2.8f;
    private const float LowFps = 50f;
    private const float HighFps = 58f;
    private const int LowWindowsToStepDown = 2;
    private const int HighWindowsToStepUp = 3;
    private const float HitchThreshold = 0.2f;
    private const float HiddenFrameLimit = 0.4f;
    private const float ChangeCooldown = 1.2f;
    private const float FastDropFps = 30f;

    private UniversalRenderPipelineAsset _urp;
    private UniversalAdditionalCameraData _camData;
    private int _state = StartState;
    private int _blockedAbove = States.Length;
    private bool _logPerf;
    private float _warmupLeft = Warmup;
    private float _cooldownLeft;
    private float _accum;
    private int _frames;
    private float _maxFrame;
    private int _lowCount;
    private int _highCount;

    public int StateIndex => _state;
    public float CurrentScale => _urp != null ? _urp.renderScale : States[_state].scale;
    public bool PostProcessingEnabled => States[_state].post;

    private void Awake()
    {
        if (Application.platform != RuntimePlatform.WebGLPlayer)
        {
            enabled = false;
            return;
        }

        _urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (_urp == null) _urp = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;

        Camera cam = Camera.main != null ? Camera.main : FindFirstObjectByType<Camera>();
        if (cam != null) _camData = cam.GetComponent<UniversalAdditionalCameraData>();

        string url = Application.absoluteURL;
        _logPerf = !string.IsNullOrEmpty(url) && (url.Contains("perf") || url.Contains("fps"));

        ApplyState(StartState, false);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        ResetSampling(hasFocus ? 0.8f : Warmup);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) ResetSampling(Warmup);
    }

    private void ResetSampling(float settle)
    {
        _warmupLeft = settle;
        _accum = 0f;
        _frames = 0;
        _maxFrame = 0f;
        _lowCount = 0;
        _highCount = 0;
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        if (dt <= 0f) return;

        if (_cooldownLeft > 0f) _cooldownLeft -= dt;

        if (dt > HiddenFrameLimit)
        {
            ResetSampling(0.5f);
            return;
        }

        if (_warmupLeft > 0f)
        {
            _warmupLeft -= dt;
            _accum = 0f;
            _frames = 0;
            _maxFrame = 0f;
            return;
        }

        _accum += dt;
        _frames++;
        if (dt > _maxFrame) _maxFrame = dt;
        if (_accum < SampleWindow) return;

        float fps = _frames / _accum;
        float worst = _maxFrame;
        _accum = 0f;
        _frames = 0;
        _maxFrame = 0f;

        bool dirty = worst > HitchThreshold;
        if (dirty)
        {
            _lowCount = 0;
            _highCount = 0;
        }
        else if (_cooldownLeft <= 0f)
        {
            Evaluate(fps);
        }

        if (_logPerf)
        {
            Debug.Log("[Perf] fps=" + fps.ToString("0.0") + " worstMs=" + (worst * 1000f).ToString("0") +
                      " scale=" + CurrentScale.ToString("0.00") + " post=" + (PostProcessingEnabled ? "on" : "off") +
                      " state=" + _state + " res=" + Screen.width + "x" + Screen.height + (dirty ? " hitch" : ""));
        }
    }

    private void Evaluate(float fps)
    {
        if (fps < LowFps)
        {
            _lowCount++;
            _highCount = 0;
            if (_lowCount >= LowWindowsToStepDown)
            {
                _lowCount = 0;
                StepDown(fps);
            }
            return;
        }

        if (fps >= HighFps)
        {
            _highCount++;
            _lowCount = 0;
            if (_highCount >= HighWindowsToStepUp)
            {
                _highCount = 0;
                StepUp();
            }
            return;
        }

        // Between the thresholds: keep the current quality and wait.
        _lowCount = 0;
        _highCount = 0;
    }

    private void StepDown(float fps)
    {
        if (_state >= States.Length - 1) return;
        if (_state < _blockedAbove) _blockedAbove = _state;
        int next = _state + 1;
        if (fps < FastDropFps && next < States.Length - 1) next++;
        ApplyState(next, true);
    }

    private void StepUp()
    {
        int candidate = _state - 1;
        if (candidate < 0 || candidate >= _blockedAbove) return;
        ApplyState(candidate, true);
    }

    private void ApplyState(int index, bool withCooldown)
    {
        _state = index;
        QualityState state = States[index];
        if (_urp != null) _urp.renderScale = state.scale;
        if (_camData != null) _camData.renderPostProcessing = state.post;
        if (withCooldown) _cooldownLeft = ChangeCooldown;
        _accum = 0f;
        _frames = 0;
        _maxFrame = 0f;
        _lowCount = 0;
        _highCount = 0;
    }
}
