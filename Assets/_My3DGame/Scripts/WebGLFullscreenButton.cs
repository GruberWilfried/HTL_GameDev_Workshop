
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class WebGLFullscreenButton : Button
{
    public override void OnPointerDown(PointerEventData eventData)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // Desktop requests pointer lock before fullscreen when the Start button is activated.
        if (Application.isMobilePlatform)
            Screen.fullScreen = true;
#else
        Screen.fullScreen = true;
#endif
        base.OnPointerDown(eventData);
    }
}
