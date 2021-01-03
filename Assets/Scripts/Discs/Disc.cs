using UnityEngine;

/// <summary>
/// Base class for throwable disc.
/// </summary>
public class Disc : Destructible
{
    [SerializeField] private Rigidbody2D Rigidbody;
    private float Speed {get; set;} = 10f;
    
    /// <summary>
    /// Represents the direction the disc is travelling.
    /// </summary>
    /// <value>Gets/Sets the normalized value of the disc's Rigidbody2D.</value>
    public Vector2 Direction
    {
        get
        {
            return Rigidbody.velocity.normalized;
        }
        set
        {
            Rigidbody.velocity = (value - (Vector2)transform.position).normalized;
        }
    }

    /// <summary>
    /// Caps the disc's max velocity.
    /// </summary>
    private void Update()
    {
        Rigidbody.velocity = Direction * Speed;
    }

    /// <summary>
    /// Sets the enabled state of the disc. Overrides Destructible.SetEnabled() to stop the disc's velocity.
    /// </summary>
    /// <param name="isEnabled"></param>
    public new void SetEnabled(bool isEnabled)
    {
        base.SetEnabled(isEnabled);
        Direction = transform.position;
    }
}
