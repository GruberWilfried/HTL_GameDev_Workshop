using MalbersAnimations;
using MalbersAnimations.Controller;
using MalbersAnimations.Controller.AI;
using MalbersAnimations.Weapons;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class WorkshopSketchMeleeRoom : MonoBehaviour
{
    [SerializeField] private MAnimal[] guards;
    private bool engaged;
    private float nextAttack;

    private void OnTriggerEnter(Collider other) => Engage(other);
    private void OnTriggerStay(Collider other) => Engage(other);

    private void Engage(Collider other)
    {
        if (engaged) return;
        var player = MAnimal.MainAnimal;
        if (!player || other != player.MainCollider) return;
        engaged = true;
        foreach (var guard in guards)
        {
            if (!guard || guard.ActiveStateID == StateEnum.Death) continue;
            var direction = player.transform.position - guard.transform.position;
            direction.y = 0;
            if (direction.sqrMagnitude > .01f)
            {
                var rotation = Quaternion.LookRotation(direction);
                guard.transform.rotation = rotation;
                if (guard.RB) guard.RB.rotation = rotation;
            }
            var control = guard.GetComponentInChildren<MAnimalAIControl>();
            if (control) control.SetTarget(player.transform, true);
        }
    }
    private void Update()
    {
        if (!engaged || Time.time < nextAttack) return;
        var player = MAnimal.MainAnimal;
        if (!player || player.ActiveStateID == StateEnum.Death) return;
        nextAttack = Time.time + 0.8f;
        foreach (var guard in guards)
        {
            if (!guard || guard.ActiveStateID == StateEnum.Death) continue;
            var manager = guard.GetComponentInChildren<MWeaponManager>();
            if (!manager) continue;
            if (!manager.WeaponIsActive)
            {
                foreach (var holster in manager.holsters)
                    if (holster.Weapon is MMelee) { manager.Holster_Equip(holster.ID); break; }
                continue;
            }
            var delta = player.transform.position - guard.transform.position;
            delta.y = 0;
            if (delta.sqrMagnitude > 6.25f) continue;
            if (delta.sqrMagnitude > 0.01f)
            {
                var rotation = Quaternion.LookRotation(delta);
                guard.transform.rotation = rotation;
                if (guard.RB) guard.RB.rotation = rotation;
            }
            if (manager.Weapon is MMelee) manager.MainAttack();
        }
    }
}


