using UnityEngine;

/// <summary>
/// Behavior for sticky disc.
/// </summary>
public class KratosDisc : Disc
{
    /// <summary>
    /// Stops the disc's movement upon collisions.
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Direction = transform.position;
    }
}
