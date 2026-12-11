using MalbersAnimations;
using MalbersAnimations.Controller;
using MalbersAnimations.Weapons;
using UnityEngine;

[RequireComponent(typeof(MAnimal), typeof(MWeaponManager))]
public sealed class ObservatoryArcher : MonoBehaviour
{
    [SerializeField] private ObservatoryCourse course;
    [SerializeField] private float range = 28f;
    [SerializeField] private float initialDelay = 0.8f;
    [SerializeField] private float drawTime = 0.9f;
    [SerializeField] private float recovery = 2.4f;

    private MAnimal animal;
    private MWeaponManager weapons;
    private MShootable configuredBow;
    private MAnimal target;
    private float nextAction;
    private bool drawing;

    private void Start()
    {
        animal = GetComponent<MAnimal>();
        weapons = GetComponent<MWeaponManager>();
        nextAction = Time.time + initialDelay;
    }

    private void Update()
    {
        if (animal.ActiveStateID == StateEnum.Death || weapons.Aimer == null || weapons.Weapon is not MShootable bow)
            return;

        if (configuredBow != bow)
        {
            // The workshop bow normally shares its ammo asset with the player's bow.
            bow.m_Ammo.UseConstant = true;
            bow.TotalAmmo = -1;
            configuredBow = bow;
        }

        var candidate = course.Player;
        if (course.Finished || !candidate || candidate.ActiveStateID == StateEnum.Death || !CanSee(candidate))
        {
            // Release the native bow while unaimed so a lost target never causes a shot through cover.
            if (drawing)
            {
                weapons.Aim_Set(false);
                weapons.MainAttackReleased();
                drawing = false;
                nextAction = Time.time + recovery;
            }
            if (target)
            {
                weapons.Aim_Set(false);
                weapons.Aimer.SetTarget(null);
                target = null;
            }
            return;
        }

        var direction = candidate.transform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), 360f * Time.deltaTime);

        if (target != candidate)
        {
            target = candidate;
            weapons.Aimer.SetTarget(target.transform);
        }
        if (Time.time < nextAction)
            return;

        if (drawing)
        {
            weapons.MainAttackReleased();
            drawing = false;
            nextAction = Time.time + recovery;
        }
        else
        {
            weapons.Aim_Set(true);
            weapons.MainAttack();
            drawing = true;
            nextAction = Time.time + drawTime;
        }
    }

    private bool CanSee(MAnimal candidate)
    {
        var eye = transform.position + Vector3.up * 1.55f;
        var chest = candidate.transform.position + Vector3.up * 1.15f;
        var delta = chest - eye;
        if (delta.sqrMagnitude > range * range)
            return false;
        return !Physics.Raycast(eye, delta.normalized, out var hit, delta.magnitude, ~0, QueryTriggerInteraction.Ignore)
            || hit.transform.IsChildOf(candidate.transform);
    }
}
