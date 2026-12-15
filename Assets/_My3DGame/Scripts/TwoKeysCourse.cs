using System.Collections;
using MalbersAnimations;
using MalbersAnimations.Controller;
using MalbersAnimations.Weapons;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class TwoKeysCourse : MonoBehaviour
{
    [System.Serializable]
    public sealed class Locker
    {
        public Transform cabinet, hinge;
        [System.NonSerialized] public bool open;
    }

    [System.Serializable]
    public sealed class Lock
    {
        public Transform key, doorway, panel;
        public Transform cabinet;
        [System.NonSerialized] public bool collected, unlocked;
    }

    public Transform spawn, finish;
    public Locker[] lockers;
    public Lock[] gates;
    bool started, restarting, completed;
    bool interactionRequested;
    string prompt, notice;
    float noticeEnd;

    void LateUpdate()
    {
        var player = MAnimal.MainAnimal;
        if (!player || restarting) return;
        if (!started)
        {
            started = true;
            if (MRespawner.instance)
                MRespawner.instance.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
            player.TeleportRot(spawn);
            player.Reset_Movement();
            player.State_Disable(11);
            var weapons = player.GetComponentInChildren<MWeaponManager>();
            if (weapons && weapons.UseHolsters)
            {
                bool old = weapons.DestroyOnDrop;
                weapons.DestroyOnDrop = true;
                weapons.Holster_Clear_All();
                weapons.DestroyOnDrop = old;
            }
        }

        var pos = player.transform.position;
        // Only the three spike beds have surfaces below deck level.
        if (pos.y < -2.35f && player.ActiveStateID != StateEnum.Death)
            player.State_Force(StateEnum.Death);
        if (player.ActiveStateID == StateEnum.Death)
        {
            restarting = true;
            StartCoroutine(Restart());
            return;
        }

        if (completed) return;
        if (gates[1].unlocked && Vector3.Distance(pos, finish.position) < 2.2f)
        {
            completed = true;
            prompt = "Course complete";
            return;
        }
        Interact(pos, Input.GetKeyDown(KeyCode.E) || interactionRequested);
        interactionRequested = false;
    }

    public void RequestInteraction() => interactionRequested = true;
    public bool CanInteract => !completed && !restarting && !string.IsNullOrEmpty(prompt);

    void Interact(Vector3 pos, bool use)
    {
        prompt = null;
        for (int i = 0; i < gates.Length; ++i)
        {
            var gate = gates[i];
            if (gate.unlocked) continue;
            if (!gate.collected && gate.key.gameObject.activeSelf &&
                Vector3.Distance(gate.key.position, pos) < 2.15f)
            {
                prompt = $"[E]  Take key {i + 1}";
                if (use)
                {
                    gate.collected = true;
                    gate.key.gameObject.SetActive(false);
                    Notify($"Key {i + 1} collected");
                }
                return;
            }
            if (Vector3.Distance(pos, gate.doorway.position) > 2.5f) continue;
            prompt = gate.collected ? $"[E]  Unlock door {i + 1}" :
                i == 0 ? "Locked  /  Search the lockers" : "Locked  /  Find the key among the moving walls";
            if (use && gate.collected)
            {
                gate.unlocked = true;
                StartCoroutine(Raise(gate.panel));
                Notify($"Door {i + 1} unlocked");
            }
            return;
        }
        Locker closest = null;
        float best = 2.15f;
        foreach (var locker in lockers)
        {
            if (locker.open) continue;
            Vector3 offset = pos - locker.cabinet.position;
            if (offset.magnitude >= best || Vector3.Dot(offset, locker.cabinet.forward) < .15f) continue;
            closest = locker;
            best = offset.magnitude;
        }
        if (closest == null) return;
        prompt = "[E]  Open locker";
        if (!use) return;
        closest.open = true;
        StartCoroutine(Swing(closest.hinge));
        foreach (var gate in gates)
            if (gate.cabinet == closest.cabinet)
            {
                gate.key.gameObject.SetActive(true);
                return;
            }
        Notify("Empty locker");
    }

    void Notify(string message)
    {
        prompt = null;
        notice = message;
        noticeEnd = Time.time + 1.5f;
    }

    static IEnumerator Swing(Transform hinge)
    {
        for (float t = 0; t < 1; t += Time.deltaTime * 2.8f)
        {
            hinge.localRotation = Quaternion.Euler(0, Mathf.SmoothStep(0, -104, t), 0);
            yield return null;
        }
        hinge.localRotation = Quaternion.Euler(0, -104, 0);
    }

    static IEnumerator Raise(Transform panel)
    {
        Vector3 start = panel.position;
        for (float t = 0; t < 1; t += Time.deltaTime * 1.4f)
        {
            panel.position = start + Vector3.up * Mathf.SmoothStep(0, 3.2f, t);
            yield return null;
        }
        panel.position = start + Vector3.up * 3.2f;
        panel.gameObject.SetActive(false);
    }

    IEnumerator Restart()
    {
        var path = gameObject.scene.path;
        yield return new WaitForSecondsRealtime(1.5f);
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(path, LoadSceneMode.Single);
#endif
    }

    void OnGUI()
    {
        string message = restarting ? "Try again" : prompt ?? (Time.time < noticeEnd ? notice : null);
        if (string.IsNullOrEmpty(message)) return;
        var style = new GUIStyle(GUI.skin.box) { fontSize = Mathf.Clamp(Screen.height / 46, 14, 26),
            alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        float width = style.CalcSize(new GUIContent(message)).x + 36;
        GUI.Box(new Rect((Screen.width - width) / 2, Screen.height * .76f, width, style.fontSize + 24), message, style);
    }
}
