using UnityEngine;
using UnityEngine.EventSystems;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public float orbitSensitivity = 0.3f;
    public float zoomSpeed = 0.22f;
    public float minDistance = 0.16f;
    public float maxDistance = 1.2f;
    public float smoothTime = 0.06f;
    public float defaultDistance = 0.45f;
    public Vector3 defaultValueDirection = new Vector3(-0.07f, 0.07f, -1f);

    public Vector3 FocusOffset => _targetOffset;

    private float _yaw;
    private float _pitch;
    private float _distance;
    private float _targetYaw;
    private float _targetPitch;
    private float _targetDistance;
    private Vector3 _lastMousePosition;
    private bool _dragging;

    private Vector3 _targetOffset;
    private Vector3 _currentOffset;
    private float _targetExtraDistance;
    private float _currentExtraDistance;

    private void OnEnable()
    {
        if (target == null)
        {
            var virus = GameObject.Find("Virus_Root");
            if (virus != null) target = virus.transform;
        }
        InitFromCurrentPosition();
    }

    public void InitFromCurrentPosition()
    {
        if (target == null) return;

        _currentOffset = _targetOffset;
        _currentExtraDistance = _targetExtraDistance;

        Vector3 offset = transform.position - (target.position + _currentOffset);
        _distance = Mathf.Clamp(offset.magnitude, minDistance, maxDistance) - _currentExtraDistance;
        _distance = Mathf.Clamp(_distance, minDistance, maxDistance);
        if (offset.sqrMagnitude < 0.000001f) offset = Vector3.back * _distance;

        Vector3 dir = offset.normalized;
        _yaw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
        _pitch = Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg;

        _targetYaw = _yaw;
        _targetPitch = _pitch;
        _targetDistance = _distance;
        ApplyTransform();
    }

    public void SetFocus(Vector3 worldOffset, float extraDistance = 0f)
    {
        _targetOffset = worldOffset;
        _targetExtraDistance = extraDistance;
    }

    public void ClearFocus()
    {
        _targetOffset = Vector3.zero;
        _targetExtraDistance = 0f;
    }

    public void ResetView()
    {
        Vector3 dir = defaultValueDirection.sqrMagnitude > 0.0001f ? defaultValueDirection.normalized : Vector3.back;
        _targetYaw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
        _targetPitch = Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg;
        _targetDistance = Mathf.Clamp(defaultDistance, minDistance, maxDistance);
    }

    public void SnapToDefault()
    {
        if (target == null)
        {
            var virus = GameObject.Find("Virus_Root");
            if (virus != null) target = virus.transform;
        }
        if (target == null) return;
        Vector3 dir = defaultValueDirection.sqrMagnitude > 0.0001f ? defaultValueDirection.normalized : Vector3.back;
        _targetYaw = _yaw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
        _targetPitch = _pitch = Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg;
        _targetDistance = _distance = Mathf.Clamp(defaultDistance, minDistance, maxDistance);
        _targetOffset = _currentOffset = Vector3.zero;
        _targetExtraDistance = _currentExtraDistance = 0f;
        _dragging = false;
        ApplyTransform();
    }

    private void Update()
    {
        if (target == null) return;

        if (Input.anyKeyDown && Input.GetKeyDown(KeyCode.R)) ResetView();

        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        if (!overUI)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            {
                _dragging = true;
                _lastMousePosition = Input.mousePosition;
            }

            if (_dragging && (Input.GetMouseButton(0) || Input.GetMouseButton(1)))
            {
                Vector3 delta = Input.mousePosition - _lastMousePosition;
                _targetYaw += delta.x * orbitSensitivity;
                _targetPitch = Mathf.Clamp(_targetPitch - delta.y * orbitSensitivity, -85f, 85f);
                _lastMousePosition = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
                _dragging = false;

            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.001f)
                _targetDistance = Mathf.Clamp(_targetDistance * (1f - scroll * zoomSpeed), minDistance, maxDistance);
        }

        float k = 1f - Mathf.Exp(-Mathf.Max(0.001f, Time.unscaledDeltaTime) / Mathf.Max(0.001f, smoothTime));
        _yaw = Mathf.LerpAngle(_yaw, _targetYaw, k);
        _pitch = Mathf.Lerp(_pitch, _targetPitch, k);
        _distance = Mathf.Lerp(_distance, _targetDistance, k);
        _currentOffset = Vector3.Lerp(_currentOffset, _targetOffset, k);
        _currentExtraDistance = Mathf.Lerp(_currentExtraDistance, _targetExtraDistance, k);

        ApplyTransform();
    }

    private void ApplyTransform()
    {
        if (target == null) return;
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        transform.rotation = rotation;
        Vector3 pivot = target.position + _currentOffset;
        transform.position = pivot - rotation * Vector3.forward * (_distance + _currentExtraDistance);
    }
}
