using UnityEngine;

public class GameManager : MonoBehaviour
{
    public OrbitCamera playerCamera;
    public GameObject toolPanel;

    private void Start()
    {
        if (InteractionManager.Instance != null) InteractionManager.Instance.SetInteractionState(true);
        if (playerCamera != null)
        {
            playerCamera.enabled = true;
            playerCamera.SnapToDefault();
        }
        if (toolPanel != null) toolPanel.SetActive(true);
    }

    private void Update()
    {
        if (Input.anyKeyDown && Input.GetKeyDown(KeyCode.F)) Screen.fullScreen = !Screen.fullScreen;
    }
}
