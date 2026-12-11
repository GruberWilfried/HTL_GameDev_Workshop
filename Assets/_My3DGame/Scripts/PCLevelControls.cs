using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class PCLevelControls : MonoBehaviour
{
    public const string CharacterScene = "Character_PC";
    private const string StartScene = "StartScene";
    private bool returningToStart;

#if UNITY_WEBGL && !UNITY_EDITOR
    private bool wasLocked;
    private bool wasFullscreen;

    public static void RequestCursorLock()
    {
        WebGLInput.stickyCursorLock = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterForSceneLoads()
    {
        SceneManager.sceneLoaded -= InstallControls;
        SceneManager.sceneLoaded += InstallControls;
    }

    private static void InstallControls(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != CharacterScene)
            return;

        var controls = new GameObject(nameof(PCLevelControls));
        SceneManager.MoveGameObjectToScene(controls, scene);
        controls.AddComponent<PCLevelControls>();
    }

    private void Update()
    {
        if (returningToStart)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ReturnToStart();
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        bool isLocked = Cursor.lockState == CursorLockMode.Locked;
        bool isFullscreen = Screen.fullScreen;

        // The browser can consume Escape and release pointer lock or fullscreen itself.
        if ((wasLocked && !isLocked) || (wasFullscreen && !isFullscreen))
        {
            ReturnToStart();
            return;
        }

        wasLocked = isLocked;
        wasFullscreen = isFullscreen;

        // Retry on a gameplay click if the browser declined the initial request.
        if (isFullscreen && !isLocked && Input.GetMouseButtonDown(0))
            RequestCursorLock();
#endif
    }

    private void ReturnToStart()
    {
        returningToStart = true;
#if UNITY_WEBGL && !UNITY_EDITOR
        Screen.fullScreen = false;
#endif
        ReleaseCursor();
        SceneManager.LoadScene(StartScene, LoadSceneMode.Single);
    }

    private void OnDestroy()
    {
        ReleaseCursor();
    }

    private static void ReleaseCursor()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
#endif
    }
}
