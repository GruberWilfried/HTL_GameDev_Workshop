using MalbersAnimations.Controller;
using UnityEngine;

public sealed class PhotoLayoutFinish : MonoBehaviour
{
    public Transform banner;
    public bool Reached { get; private set; }

    void OnTriggerEnter(Collider other)
    {
        var player = MAnimal.MainAnimal;
        if (player && other == player.MainCollider) Reached = true;
    }

    void Update()
    {
        if (Reached)
            banner.localPosition = Vector3.MoveTowards(banner.localPosition,
                new Vector3(.9f, 4.1f, 0), 3f * Time.deltaTime);
    }

    void OnGUI()
    {
        if (!Reached) return;
        var style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 26 };
        GUI.Box(new Rect(Screen.width / 2f - 150, 40, 300, 60), "Level complete!", style);
    }
}
