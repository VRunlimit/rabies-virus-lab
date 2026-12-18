using System;
using System.Collections;
using UnityEngine;

public class CameraIntroFly : MonoBehaviour
{
    public Transform lookTarget;
    public Vector3 viewDirection = new Vector3(-0.07f, 0.07f, -1f);
    public float endDistance = 0.5f;
    public float startDistanceFactor = 1.9f;
    public float heightOffset = 0.12f;
    public float duration = 1.9f;

    public event Action OnCompleted;
    public bool IsPlaying { get; private set; }

    private Vector3 _startPos;
    private Vector3 _endPos;
    private Quaternion _startRot;
    private Quaternion _endRot;
    private Coroutine _routine;

    private void ComputePoses()
    {
        if (lookTarget == null)
        {
            _endPos = transform.position;
            _endRot = transform.rotation;
            _startPos = _endPos;
            _startRot = _endRot;
            return;
        }

        Vector3 dir = viewDirection.sqrMagnitude > 0.0001f ? viewDirection.normalized : Vector3.back;

        _endPos = lookTarget.position + dir * endDistance;
        _endRot = Quaternion.LookRotation(lookTarget.position - _endPos);

        _startPos = lookTarget.position + dir * (endDistance * startDistanceFactor) + Vector3.up * heightOffset;
        _startRot = Quaternion.LookRotation(lookTarget.position - _startPos);
    }

    public void Play()
    {
        ComputePoses();
        transform.position = _startPos;
        transform.rotation = _startRot;
        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(Run());
    }

    public void Stop()
    {
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }
        IsPlaying = false;
    }

    private IEnumerator Run()
    {
        IsPlaying = true;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duration);
            float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
            transform.position = Vector3.Lerp(_startPos, _endPos, s);
            transform.rotation = Quaternion.Slerp(_startRot, _endRot, s);
            yield return null;
        }
        transform.position = _endPos;
        transform.rotation = _endRot;
        IsPlaying = false;
        _routine = null;
        OnCompleted?.Invoke();
    }
}
