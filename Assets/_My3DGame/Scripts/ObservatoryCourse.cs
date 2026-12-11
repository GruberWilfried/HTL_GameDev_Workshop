using MalbersAnimations;
using MalbersAnimations.Controller;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class ObservatoryCourse : MonoBehaviour
{
    [SerializeField] private MAnimal player;
    [SerializeField] private MRespawner respawner;
    [SerializeField] private Transform start;
    [SerializeField] private Transform checkpoint;
    [SerializeField] private Transform goal;
    [SerializeField] private float fallHeight = -4f;

    public MAnimal Player => player;
    public bool Finished { get; private set; }
    private bool checkpointReached;
    private float startedAt;
    private float finishedIn;

    private void Start()
    {
        startedAt = Time.time;
        respawner.OnRespawned.AddListener(BindPlayer);
    }

    private void OnDestroy() => respawner.OnRespawned.RemoveListener(BindPlayer);

    private void BindPlayer(GameObject instance) => player = instance.GetComponent<MAnimal>();

    private void Update()
    {
        if (!player || player.ActiveStateID == StateEnum.Death)
            return;

        if (player.transform.position.y < fallHeight || Keyboard.current?.backspaceKey.wasPressedThisFrame == true)
        {
            ReturnToPlatform();
            return;
        }

        if (Finished || !player.Grounded)
            return;

        if (!checkpointReached && Near(checkpoint, 3f))
        {
            checkpointReached = true;
            respawner.transform.SetPositionAndRotation(checkpoint.position, checkpoint.rotation);
        }

        if (checkpointReached && Near(goal, 3f))
        {
            finishedIn = Time.time - startedAt;
            Finished = true;
            player.StopMoving();
        }
    }

    private bool Near(Transform marker, float radius)
    {
        var offset = player.transform.position - marker.position;
        return Mathf.Abs(offset.y) < 0.6f && new Vector2(offset.x, offset.z).sqrMagnitude <= radius * radius;
    }

    private void ReturnToPlatform()
    {
        player.Mode_Interrupt();
        player.TeleportRot(checkpointReached ? checkpoint : start);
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
        var jump = player.State_Get<JumpBasic>();
        if (jump)
            jump.JumpsPerformanced = 0;
    }

    private void OnGUI()
    {
        string status = Finished
            ? $"Observatory reached  |  {System.TimeSpan.FromSeconds(finishedIn):mm\\:ss}"
            : checkpointReached ? "Checkpoint active  |  Reach the observatory gate" : "Reach the gold checkpoint terrace";
        GUI.Box(new Rect(16, 16, 320, 32), status);
    }
}
