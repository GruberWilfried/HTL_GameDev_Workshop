using System.Collections;
using MalbersAnimations;
using MalbersAnimations.Controller;
using MalbersAnimations.Weapons;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class WorkshopSketchSpawn : MonoBehaviour
{
    private bool placed;
    private bool restarting;

    private void LateUpdate()
    {
        if (placed)
        {
            var activePlayer = MAnimal.MainAnimal;
            if (!restarting && activePlayer && activePlayer.ActiveStateID == StateEnum.Death)
            {
                restarting = true;
                StartCoroutine(RestartLevel());
            }
            return;
        }
        var player = MAnimal.MainAnimal;
        if (!player) return;
        if (MRespawner.instance)
            MRespawner.instance.transform.SetPositionAndRotation(transform.position, transform.rotation);
        player.TeleportRot(transform);
        player.Reset_Movement();
        // Glide is unlocked by the native Malbers glider pickup (State_Replace).
        player.State_Disable(11);
        // The shared character scene starts with weapons; this level supplies them as pickups.
        var weapons = player.GetComponentInChildren<MWeaponManager>();
        if (weapons && weapons.UseHolsters)
        {
            bool destroyOnDrop = weapons.DestroyOnDrop;
            weapons.DestroyOnDrop = true;
            weapons.Holster_Clear_All();
            weapons.DestroyOnDrop = destroyOnDrop;
        }
        placed = true;
    }
    // Keep scene restart local to this level even if a reusable Malbers
    // respawner is configured to reset only the character.
    private IEnumerator RestartLevel()
    {
        var level = gameObject.scene;
        yield return new WaitForSecondsRealtime(1.5f);
        if (level.isLoaded)
            SceneManager.LoadScene(level.path, LoadSceneMode.Single);
    }
}
