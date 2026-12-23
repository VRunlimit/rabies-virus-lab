using UnityEngine;
using UnityEngine.EventSystems;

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

    private void Start()
    {
        // Keyboard shortcuts (Space/R/Esc/1-5) are handled by gameplay scripts.
        // Disable UI Submit so Space does not re-trigger the previously clicked button
        // (e.g. opening the stage description when pausing).
        if (EventSystem.current != null)
        {
            EventSystem.current.sendNavigationEvents = false;
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
