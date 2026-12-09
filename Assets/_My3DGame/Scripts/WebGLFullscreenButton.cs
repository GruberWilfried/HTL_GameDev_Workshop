
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class WebGLFullscreenButton : Button
{
    public override void OnPointerDown(PointerEventData eventData)
    {

        Screen.fullScreen = true;
        Debug.Log("FullScreen On!");
        base.OnPointerDown(eventData);
    }
}
