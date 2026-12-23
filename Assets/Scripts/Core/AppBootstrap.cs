using UnityEngine;

public class AppBootstrap : MonoBehaviour
{
    private void Awake()
    {
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = 60;
        QualitySettings.antiAliasing = 0;
        QualitySettings.shadowDistance = 0f;
        QualitySettings.realtimeReflectionProbes = false;
    }
}
