using UnityEngine;
using UnityEngine.EventSystems;

public class AppBootstrap : MonoBehaviour
{
    private void Awake()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            // Let the browser's requestAnimationFrame drive frames at the display refresh rate
            // (60/120/144 Hz) so motion stays smooth and does not hitch on a fixed FPS limiter.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
        }
        else
        {
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = 60;
        }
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
