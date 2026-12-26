using Fusion;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(NetworkObject))]
public class NetworkPlayerMovement : NetworkBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float gravity = -9.81f;

    private CharacterController controller;

    [Networked]
    public float VerticalVelocity { get; set; }

    public override void Spawned()
    {
        controller = GetComponent<CharacterController>();

        Debug.Log(
            $"[Movement] Spawned | " +
            $"Input Authority: {Object.HasInputAuthority} | " +
            $"State Authority: {Object.HasStateAuthority}"
        );
    }

    public override void FixedUpdateNetwork()
    {
        if (controller == null)
            return;

        if (!Object.HasStateAuthority)
            return;

        Vector2 moveInput = Vector2.zero;

        if (GetInput(out NetworkPlayerInput input))
        {
            moveInput = input.Move;
        }

        Vector3 movement = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        movement = Vector3.ClampMagnitude(
            movement, 1f
        );

        if (controller.isGrounded &&
            VerticalVelocity < 0f)
        {
            VerticalVelocity = -2f;
        }

        VerticalVelocity +=
            gravity * Runner.DeltaTime;

        Vector3 velocity =
            movement * moveSpeed +
            Vector3.up * VerticalVelocity;

        controller.Move(
            velocity * Runner.DeltaTime
        );
    }
}