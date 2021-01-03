using UnityEngine;

/// <summary>
/// Base class for destructible objects.
/// </summary>
public class Destructible : MonoBehaviour
{
    [SerializeField] protected SpriteRenderer SpriteRenderer;
    [SerializeField] protected Collider2D[] Colliders;

    /// <summary>
    /// Sets the enabled state of the object's SpriteRenderer and Collider2D.
    /// </summary>
    /// <param name="isEnabled">Whether the object is enabled.</param>
    protected void SetEnabled(bool isEnabled)
    {
        SpriteRenderer.enabled = isEnabled;
        foreach (Collider2D collider in Colliders)
        {
            collider.enabled = isEnabled;
        }
    }
}