using MalbersAnimations;
using MalbersAnimations.Controller;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public sealed class SteveGymPractice : MonoBehaviour
{
    [SerializeField] private MAnimal player;
    [SerializeField] private MRespawner respawner;
    [SerializeField] private ModeID rollMode;
    [SerializeField] private Transform hub;
    [SerializeField] private Transform[] checkpoints;
    [SerializeField] private BoxCollider[] jumpLanes;
    [SerializeField] private float fallHeight = -3f;

    private JumpBasic jump;
    private Transform checkpoint;
    private int normalJumpCount;

    private void Start()
    {
        checkpoint = hub;
        BindPlayer(player.gameObject);
        if (respawner)
            respawner.OnRespawned.AddListener(BindPlayer);
    }

    private void OnDestroy()
    {
        if (respawner)
            respawner.OnRespawned.RemoveListener(BindPlayer);
    }

    private void BindPlayer(GameObject instance)
    {
        player = instance.GetComponent<MAnimal>();
        jump = player ? player.State_Get<JumpBasic>() : null;
        if (jump)
            normalJumpCount = jump.Jumps.Value;
    }

    private void Update()
    {
        if (!player || !hub)
            return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.homeKey.wasPressedThisFrame)
        {
            checkpoint = hub;
            Restart();
            return;
        }

        if (player.transform.position.y < fallHeight ||
            (keyboard != null && keyboard.backspaceKey.wasPressedThisFrame))
        {
            Restart();
            return;
        }

        UpdateJumpLimit();
        Gamepad gamepad = Gamepad.current;
        if (rollMode && ((keyboard != null && keyboard.ctrlKey.wasPressedThisFrame) ||
            (gamepad != null && gamepad.buttonWest.wasPressedThisFrame)))
            player.Mode_TryActivate(rollMode.ID, 1);

        if (!player.Grounded)
            return;

        Vector3 position = player.transform.position;
        foreach (Transform candidate in checkpoints)
        {
            Vector3 offset = position - candidate.position;
            if (Mathf.Abs(offset.x) <= 1.65f && Mathf.Abs(offset.z) <= 1.65f &&
                Mathf.Abs(offset.y) <= 0.30f)
            {
                checkpoint = candidate;
                break;
            }
        }
    }

    private void UpdateJumpLimit()
    {
        if (!jump)
            return;

        int jumpLimit = normalJumpCount;
        for (int i = 0; i < jumpLanes.Length; i++)
        {
            if (jumpLanes[i].bounds.Contains(player.transform.position))
            {
                jumpLimit = i + 1;
                break;
            }
        }

        jump.Jumps.Value = jumpLimit;
    }

    private void Restart()
    {
        player.Mode_Interrupt();
        player.TeleportRot(checkpoint);
        player.Reset_Movement();
        player.ResetInertiaSpeed(Vector3.zero);
        player.ResetGravityValues();
        player.ExternalForce = Vector3.zero;
        player.CurrentExternalForce = Vector3.zero;
        if (player.RB && !player.RB.isKinematic)
        {
            player.RB.linearVelocity = Vector3.zero;
            player.RB.angularVelocity = Vector3.zero;
        }

        player.State_Force(StateEnum.Idle);
        if (jump)
            jump.JumpsPerformanced = 0;

        UpdateJumpLimit();
    }
}
