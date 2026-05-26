using UnityEngine;
using Unity.Netcode;
using System.Xml.Serialization;

public class NetworkPlayerController : NetworkBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float gravity = -9.81f;
    [SerializeField] float groundedGravity = -2f;

    //Jump mechanics
    [SerializeField] float jumpForce = 5f;
    [SerializeField] KeyCode jumpKey = KeyCode.UpArrow;

    private CharacterController controller;
    private float verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if(!IsOwner)
        {
            return;
        }

        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector2 inputDirection = new Vector2(horizontalInput, verticalInput);
        bool jumpPressed = Input.GetKeyDown(jumpKey);

        MovePlayerRPC(inputDirection, jumpPressed);
    }
    [Rpc(SendTo.Server)]
    private void MovePlayerRPC(Vector2 movementInput, bool jumpPressed)
    {
        MovePlayer(movementInput, jumpPressed);
    }

    private void MovePlayer(Vector2 movementInput, bool jumpPressed)
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedGravity;
        }
        if(jumpPressed)
        {
            verticalVelocity = jumpForce;
        }
        
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        Vector3 moveDirection = new Vector3(movementInput.x, 0f, movementInput.y).normalized;
        Vector3 horizontalMovement = moveDirection * moveSpeed;
        Vector3 verticalMovement = Vector3.up * verticalVelocity;

        Vector3 finalMovement = horizontalMovement + verticalMovement;
        controller.Move(finalMovement * Time.deltaTime);
    }
}
