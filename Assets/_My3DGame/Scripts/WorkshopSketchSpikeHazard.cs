using MalbersAnimations;
using MalbersAnimations.Controller;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class WorkshopSketchSpikeHazard : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) => KillPlayer(other);
    private void OnTriggerStay(Collider other) => KillPlayer(other);

    private static void KillPlayer(Collider other)
    {
        var player = MAnimal.MainAnimal;
        if (!player || player.ActiveStateID == StateEnum.Death) return;
        // Ignore the player's large lock-on and enemy-search trigger volumes.
        // Only physical contact by the character capsule is lethal.
        if (other == player.MainCollider)
            player.State_Force(StateEnum.Death);
    }
}
