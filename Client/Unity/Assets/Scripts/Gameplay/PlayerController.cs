using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float sprintSpeed = 9f;
    public float jumpHeight = 1.8f;
    public float gravity = -20f;
    public VariableJoystick joystick;

    private CharacterController controller;
    private Vector3 velocity;
    private float sendTimer;

    private void Awake() { controller = GetComponent<CharacterController>(); }

    private void Update()
    {
        Vector2 input = joystick != null ? new Vector2(joystick.Horizontal,joystick.Vertical) : new Vector2(Input.GetAxis("Horizontal"),Input.GetAxis("Vertical"));
        if (Input.GetKey(KeyCode.W)) input.y = 1;
        if (Input.GetKey(KeyCode.S)) input.y = -1;
        if (Input.GetKey(KeyCode.A)) input.x = -1;
        if (Input.GetKey(KeyCode.D)) input.x = 1;

        var move = (Camera.main.transform.right * input.x + Camera.main.transform.forward * input.y);
        move.y = 0;
        move.Normalize();
        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
        controller.Move(move * speed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0) velocity.y = -2f;
        if (Input.GetButtonDown("Jump")) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        if (move.sqrMagnitude > 0.01f)
        {
            var target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation,target,12f*Time.deltaTime);
        }

        sendTimer -= Time.deltaTime;
        if (sendTimer <= 0)
        {
            RealtimeClient.Instance?.SendMove(transform.position, transform.eulerAngles.y);
            sendTimer = 0.1f;
        }
    }

    public void Jump() { if (controller.isGrounded) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity); }
}
