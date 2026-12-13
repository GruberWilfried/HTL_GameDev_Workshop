using UnityEngine;
using UnityEngine.InputSystem;

namespace SchoolHall
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D), typeof(SpriteRenderer))]
    public sealed class StudentRunner : MonoBehaviour
    {
        [SerializeField] private float runSpeed = 6f;
        [SerializeField] private float jumpSpeed = 10.5f;
        [SerializeField] private Camera followCamera;
        [SerializeField] private Collider2D classroomDoor;

        private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
        private Rigidbody2D body;
        private SpriteRenderer sprite;
        private Vector2 spawn;
        private InputAction move;
        private InputAction jump;
        private InputAction restart;
        private float jumpUntil;
        private float groundedUntil;
        private bool arrived;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            sprite = GetComponent<SpriteRenderer>();
            spawn = body.position;
            move = new InputAction("Run", InputActionType.Value);
            move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
            move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/leftArrow").With("Positive", "<Keyboard>/rightArrow");
            move.AddBinding("<Gamepad>/leftStick/x");
            jump = new InputAction("Jump", binding: "<Keyboard>/space");
            jump.AddBinding("<Gamepad>/buttonSouth");
            restart = new InputAction("Restart", binding: "<Keyboard>/r");
            restart.AddBinding("<Gamepad>/start");
        }

        private void OnEnable()
        {
            move.Enable();
            jump.Enable();
            restart.Enable();
            jumpUntil = groundedUntil = -1f;
        }

        private void OnDisable()
        {
            move.Disable();
            jump.Disable();
            restart.Disable();
        }

        private void OnDestroy()
        {
            move.Dispose();
            jump.Dispose();
            restart.Dispose();
        }

        private void Update()
        {
            if (restart.WasPressedThisFrame() || body.position.y < -4f)
            {
                arrived = false;
                body.position = spawn;
                body.linearVelocity = Vector2.zero;
                sprite.flipX = false;
                jumpUntil = groundedUntil = -1f;
            }
            if (jump.WasPressedThisFrame())
                jumpUntil = Time.time + 0.12f;
        }

        private void FixedUpdate()
        {
            Vector2 velocity = body.linearVelocity;
            if (velocity.y <= 0.1f)
            {
                int count = body.GetContacts(contacts);
                for (int i = 0; i < count; i++)
                    if (contacts[i].normal.y > 0.65f)
                        groundedUntil = Time.time + 0.09f;
            }
            float axis = arrived ? 0f : move.ReadValue<float>();
            velocity.x = axis * runSpeed;
            if (Mathf.Abs(axis) > 0.05f)
                sprite.flipX = axis < 0f;

            if (!arrived && Time.time <= jumpUntil && Time.time <= groundedUntil)
            {
                velocity.y = jumpSpeed;
                jumpUntil = groundedUntil = -1f;
            }
            body.linearVelocity = velocity;
        }

        private void LateUpdate()
        {
            Vector3 position = followCamera.transform.position;
            float target = Mathf.Clamp(transform.position.x + 2f, 3f, classroomDoor.transform.position.x - 1f);
            position.x = Mathf.Lerp(position.x, target, 1f - Mathf.Exp(-8f * Time.deltaTime));
            followCamera.transform.position = position;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == classroomDoor)
                arrived = true;
        }

        private void OnGUI()
        {
            string message = arrived ? "Made it to class!   |   R to play again" : "Room 101  >   |   A/D or arrows to run   |   Space to jump";
            GUI.Box(new Rect(12f, 12f, Mathf.Min(355f, Screen.width - 24f), 28f), message);
        }
    }
}
