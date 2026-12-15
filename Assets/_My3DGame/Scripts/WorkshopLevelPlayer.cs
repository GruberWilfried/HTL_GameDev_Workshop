using System.Collections;
using System.Linq;
using MalbersAnimations;
using MalbersAnimations.Controller;
using MalbersAnimations.Weapons;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class WorkshopLevelPlayer : MonoBehaviour
{
    public const string MobileCharacterScene = "Character_Smartphone";

#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern int WorkshopUsesTouch();

    public static bool UseMobileControls => WorkshopUsesTouch() != 0 || Application.isMobilePlatform;
#else
    public static bool UseMobileControls => Application.isMobilePlatform;
#endif

    [SerializeField] private bool unlockGliderWithPickup;
    [SerializeField] private bool restartOnDeath = true;

    private static string selectedLevel;
    private static bool selectedMobile;

    private MAnimal touchPlayer;
    private MWeaponManager touchWeapons;
    private TwoKeysCourse course;
    private GameObject attack, glide, actionButton, aim, reload, pickup;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSelection() => selectedLevel = null;

    public static void SelectControls(string level, bool mobile)
    {
        selectedLevel = level;
        selectedMobile = mobile;
    }

    private IEnumerator Start()
    {
        var level = gameObject.scene;
        bool mobile = selectedLevel == level.name ? selectedMobile : UseMobileControls;
        string controlsName = mobile ? MobileCharacterScene : PCLevelControls.CharacterScene;
        yield return SceneManager.LoadSceneAsync(controlsName, LoadSceneMode.Additive);

        var controls = SceneManager.GetSceneByName(controlsName);
        if (!controls.isLoaded) yield break;

        var roots = controls.GetRootGameObjects();
        var player = roots.SelectMany(root => root.GetComponentsInChildren<MAnimal>())
            .FirstOrDefault(animal => animal.isPlayer.Value);
        if (!player)
        {
            Debug.LogError($"No player was found in {controlsName}.", this);
            yield break;
        }

        // The shared scenes include demo props which have no spawn in these levels.
        foreach (var root in roots)
            if (root.name == "Pick Shorts" || root.name == "Zone Spring Pad")
                root.SetActive(false);
        var demoWeapons = player.transform.parent?.Find("Weapons");
        if (demoWeapons) demoWeapons.gameObject.SetActive(false);

        if (unlockGliderWithPickup)
            player.State_Disable(StateEnum.Glide);

        if (mobile)
        {
            if (!EventSystem.current)
            {
                var events = new GameObject("Mobile EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                SceneManager.MoveGameObjectToScene(events, controls);
            }

            ConfigureTouchControls(roots, player);
        }

        // The level owns retries so reloading it also rebuilds the selected controls.
        var demoRespawner = MRespawner.instance;
        if (demoRespawner)
        {
            SceneManager.MoveGameObjectToScene(demoRespawner.gameObject, level);
            demoRespawner.enabled = false;
        }

        player.TeleportRot(transform);
        player.Reset_Movement();

        // Malbers equips its demo weapons one frame after enabling the rig.
        yield return null;
        var weapons = player.GetComponentInChildren<MWeaponManager>();
        if (weapons && weapons.UseHolsters)
        {
            weapons.StartWeapon = null;
            bool destroyOnDrop = weapons.DestroyOnDrop;
            weapons.DestroyOnDrop = true;
            weapons.Holster_Clear_All();
            weapons.DestroyOnDrop = destroyOnDrop;
        }
        if (restartOnDeath)
        {
            yield return new WaitUntil(() => !player || player.ActiveStateID == StateEnum.Death);
            yield return new WaitForSecondsRealtime(1.5f);
            SceneManager.LoadScene(level.path, LoadSceneMode.Single);
        }
    }

    private void ConfigureTouchControls(GameObject[] roots, MAnimal player)
    {
        touchPlayer = player;
        touchWeapons = player.GetComponentInChildren<MWeaponManager>();
        course = GetComponentInParent<TwoKeysCourse>();
        var widgets = roots.SelectMany(root => root.GetComponentsInChildren<RectTransform>(true)).ToArray();
        GameObject Widget(string name) => widgets.First(t => t.name == name).gameObject;

        // The Malbers drag handler needs a raycastable graphic even on an invisible pad.
        var lookArea = Widget("Mobile JoyStick Area (Camera)").GetComponent<Graphic>();
        lookArea.color = Color.clear;
        lookArea.raycastTarget = true;
        lookArea.enabled = true;

        attack = Widget("Mobile B Attack");
        // Pickup prompts hide the shared action group, even for arrows on the ground.
        // Keep attack in its own screen slot while the other actions swap.
        attack.transform.SetParent(attack.transform.parent.parent, true);
        glide = Widget("Mobile B Glide");
        aim = Widget("Mobile JoyStick (Aim)");
        reload = Widget("Mobile B Reload");
        pickup = Widget("Mobile B PickUp");
        actionButton = Widget("Mobile B Action");
        if (course) actionButton.GetComponent<Button>().onClick.AddListener(course.RequestInteraction);
    }

    private void LateUpdate()
    {
        if (!touchPlayer) return;

        var weapon = touchWeapons && touchWeapons.WeaponIsActive ? touchWeapons.Weapon : null;
        var ranged = weapon as MShootable;
        bool canReload = ranged && ranged.HasReload && !ranged.IsReloading &&
            ranged.TotalAmmo != 0 && ranged.AmmoInChamber < ranged.ChamberSize;
        SetVisible(attack, weapon is MMelee || ranged);
        SetVisible(aim, ranged);
        SetVisible(reload, canReload);
        SetVisible(glide, unlockGliderWithPickup && touchPlayer.State_Get<Glide>()?.Active == true);

        var body = touchPlayer.transform;
        bool atWall = Physics.Raycast(body.position + Vector3.up, body.forward, out var hit,
            1.15f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && hit.collider.CompareTag("Climb");
        SetVisible(actionButton, !pickup.activeInHierarchy && !canReload &&
            (atWall || touchPlayer.ActiveStateID == StateEnum.Climb || (course && course.CanInteract)));
    }

    private static void SetVisible(GameObject widget, bool visible)
    {
        if (widget.activeSelf != visible) widget.SetActive(visible);
    }
}
