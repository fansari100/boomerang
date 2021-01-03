using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controls the player's disc combat logic.
/// </summary>
public class PlayerCombat : MonoBehaviour
{
    /// <summary>
    /// Represents the player's current possible action.
    /// </summary>
    private enum ActionState
    {
        Throw,
        Recall,
        None
    }

    [SerializeField] private GameObject[] DiscPrefabs;
    [SerializeField] private GameObject DiscPrefab;
    [SerializeField] private CircleCollider2D GrabCollider;
    
    private Disc Disc {get; set;} = null;
    private Vector2 AimPosition {get; set;} = Vector2.zero;
    private ActionState Action {get; set;} = ActionState.Throw;

    /// <summary>
    /// Handles the player's disc choice action.
    /// </summary>
    /// <param name="callbackContext"></param>
    public void ChooseDiscEvent(InputAction.CallbackContext callbackContext)
    {
        // Only want to receive the key down event.
        if (callbackContext.started)
        {
            int key = (int)(callbackContext.ReadValue<float>());
            ChooseDisc(key);
        }
    }

    /// <summary>
    /// Handles the player's aim action (mouse position).
    /// </summary>
    /// <param name="callbackContext"></param>
    public void AimEvent(InputAction.CallbackContext callbackContext)
    {
        // Need to convert screen coordinates to world coordinates.
        AimPosition = Camera.main.ScreenToWorldPoint(callbackContext.ReadValue<Vector2>());
    }

    /// <summary>
    /// Handles the player's disc action.
    /// </summary>
    /// <param name="callbackContext"></param>
    public void DiscEvent(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.started)
        {
            switch(Action)
            {
                case ActionState.Throw:
                    ThrowDisc();
                    break;
                case ActionState.Recall:
                    RecallDisc();
                    break;
            }
        }
    }

    /// <summary>
    /// Sets the player's disc.
    /// </summary>
    /// <param name="index">The index value of the disc in the DiscPrefabs.</param>
    private void ChooseDisc(int index)
    {
        if (index > 0 && index < DiscPrefabs.Length && Action == ActionState.Throw)
        {
            DiscPrefab = DiscPrefabs[index];
            // Need to destroy the current disc so a new one can be respawned when throwing.
            if (Disc != null)
            {
                Destroy(Disc.gameObject);
                Disc = null;
            }
        }
    }

    /// <summary>
    /// Throws the player's disc in the direction of the current AimPosition.
    /// </summary>
    private void ThrowDisc()
    {
        SpawnDisc();
        Disc.Direction = AimPosition;
        // Cannot grab the disc until the disc fires out of the player's collider.
        Action = ActionState.None;
    }

    /// <summary>
    /// Spawns the player's disc at the player's location and activates it.
    /// </summary>
    private void SpawnDisc()
    {
        if (Disc == null)
        {
            Disc = Instantiate(DiscPrefab).GetComponent<Disc>();
        }
        Disc.transform.position = GrabCollider.bounds.center;
        Disc.SetEnabled(true);
    }

    /// <summary>
    /// Recalls the player's disc to the player's current position.
    /// </summary>
    private void RecallDisc()
    {
        Disc.Direction = transform.position;
    }

    /// <summary>
    /// Sets the player's action to the recall state. Triggered when the player's disc leaves the collider after firing.
    /// </summary>
    /// <param name="collider"></param>
    private void OnTriggerExit2D(Collider2D collider)
    {
        Action = ActionState.Recall;
    }

    /// <summary>
    /// Grabs the thrown disc.
    /// </summary>
    /// <param name="collider"></param>
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (Action == ActionState.Recall)
        {
            Disc.SetEnabled(false);
            Action = ActionState.Throw;
        }
    }
}