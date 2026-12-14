using MalbersAnimations;
using MalbersAnimations.Controller;
using MalbersAnimations.Controller.AI;
using MalbersAnimations.Weapons;
using UnityEngine;

// The stock brain is disabled on these instances. Each sentry acquires its own target.
public sealed class TwoKeysGuard : MonoBehaviour
{
    [Range(0, 360)] public float fieldOfView = 130;
    public float range = 16;
    public bool Pursuing { get; private set; }

    MAnimal animal;
    MAnimalAIControl control;
    MWeaponManager weapons;
    Quaternion initialFacing;
    float nextAction;
    readonly RaycastHit[] hits = new RaycastHit[24];

    void Awake()
    {
        animal = GetComponent<MAnimal>();
        weapons = GetComponentInChildren<MWeaponManager>();
        control = GetComponentInChildren<MAnimalAIControl>();
        initialFacing = transform.rotation;
    }

    bool ClearSight(MAnimal player, Vector3 delta)
    {
        int count = Physics.RaycastNonAlloc(transform.position + Vector3.up * 1.45f,
            delta.normalized, hits, delta.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; ++i)
        {
            var t = hits[i].collider.transform;
            if (!t.IsChildOf(transform) && !t.IsChildOf(player.transform)) return false;
        }
        return true;
    }

    void Update()
    {
        var player = MAnimal.MainAnimal;
        if (!player || player.ActiveStateID == StateEnum.Death || animal.ActiveStateID == StateEnum.Death) return;
        Vector3 delta = player.transform.position - transform.position;
        if (!Pursuing)
        {
            if (delta.sqrMagnitude > range * range ||
                Vector3.Angle(initialFacing * Vector3.forward, delta) > fieldOfView * .5f ||
                !ClearSight(player, delta)) return;
            Pursuing = true;
            control.SetTarget(player.transform, true);
        }
        if (Time.time < nextAction) return;
        nextAction = Time.time + .75f;
        if (!weapons.WeaponIsActive)
        {
            foreach (var slot in weapons.holsters)
                if (slot.Weapon is MMelee) { weapons.Holster_Equip(slot.ID); break; }
            return;
        }
        if (delta.sqrMagnitude > 6.25f || !ClearSight(player, delta)) return;
        delta.y = 0;
        if (delta.sqrMagnitude > .01f)
        {
            transform.rotation = Quaternion.LookRotation(delta);
            if (animal.RB) animal.RB.rotation = transform.rotation;
        }
        if (weapons.Weapon is MMelee) weapons.MainAttack();
    }
}
