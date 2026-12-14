using MalbersAnimations;
using MalbersAnimations.Controller;
using MalbersAnimations.Weapons;
using UnityEngine;

[RequireComponent(typeof(MAnimal), typeof(MWeaponManager))]
public sealed class WorkshopSketchArcher : MonoBehaviour
{
    private MAnimal animal;
    private MWeaponManager weapons;
    private MShootable bow;
    private float nextAction;
    private bool drawing;

    private void Start()
    {
        animal = GetComponent<MAnimal>();
        weapons = GetComponent<MWeaponManager>();
        nextAction = Time.time + 1f;
    }

    private void Update()
    {
        if (animal.ActiveStateID == StateEnum.Death || weapons.Aimer == null || weapons.Weapon is not MShootable currentBow) return;
        if (bow != currentBow)
        {
            bow = currentBow;
            bow.m_Ammo.UseConstant = true;
            bow.TotalAmmo = -1;
        }
        var target = MAnimal.MainAnimal;
        if (!target || target == animal || target.ActiveStateID == StateEnum.Death || !Visible(target))
        {
            if (drawing)
            {
                weapons.Aim_Set(false);
                weapons.MainAttackReleased();
                drawing = false;
                nextAction = Time.time + 1.5f;
            }
            weapons.Aim_Set(false);
            weapons.Aimer.SetTarget(null);
            return;
        }
        Vector3 flat = target.transform.position - transform.position;
        flat.y = 0f;
        if (flat.sqrMagnitude > .01f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(flat), 360f * Time.deltaTime);
        weapons.Aimer.SetTarget(target.transform);
        if (Time.time < nextAction) return;
        if (drawing)
        {
            weapons.MainAttackReleased();
            drawing = false;
            nextAction = Time.time + 2.4f;
        }
        else
        {
            weapons.Aim_Set(true);
            weapons.MainAttack();
            drawing = true;
            nextAction = Time.time + .9f;
        }
    }

    private bool Visible(MAnimal target)
    {
        Vector3 eye = transform.position + Vector3.up * 1.55f;
        Vector3 delta = target.transform.position + Vector3.up * 1.15f - eye;
        return delta.sqrMagnitude < 28f * 28f &&
            (!Physics.Raycast(eye, delta.normalized, out var hit, delta.magnitude, ~0, QueryTriggerInteraction.Ignore) ||
             hit.transform.IsChildOf(target.transform));
    }
}
