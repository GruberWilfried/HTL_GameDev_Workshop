using System.Collections;
using System.Linq;
using MalbersAnimations;
using MalbersAnimations.Controller;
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

            var action = roots.SelectMany(root => root.GetComponentsInChildren<Button>(true))
                .FirstOrDefault(button => button.name == "Mobile B Action");
            if (action)
            {
                action.gameObject.SetActive(true);
                var course = GetComponentInParent<TwoKeysCourse>();
                if (course) action.onClick.AddListener(course.RequestInteraction);
            }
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
}
