using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controls the player's movement.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D Rigidbody;
    private float Speed {get; set;} = 10f;
    private Vector2 Direction {get; set;} = Vector2.zero;

    /// <summary>
    /// Updates the player's movement.
    /// </summary>
    private void Update()
    {
        Move();
    }

    /// <summary>
    /// Sets Direction. Called whenever a movement input is received.
    /// </summary>
    /// <param name="callbackContext">CallbackContext containing the movement direction value.</param>
    public void MoveEvent(InputAction.CallbackContext callbackContext)
    {
        Direction = callbackContext.ReadValue<Vector2>().normalized;
    }

    /// <summary>
    /// Moves the player's rigidbody in the current direction.
    /// </summary>
    private void Move()
    {
        Rigidbody.MovePosition(Rigidbody.position + (Direction * Speed * Time.deltaTime));
    }
}