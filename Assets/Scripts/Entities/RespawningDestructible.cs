using UnityEngine;
using System.Collections;

/// <summary>
/// Destructible object that can respawn.
/// </summary>
public class RespawningDestructible : Destructible
{
    private float RespawnTimer {get; set;} = 3f;

    /// <summary>
    /// Despawns and respawns the object. The Layer Collision Matrix details which layers can trigger this method.
    /// </summary>
    /// <param name="collider"></param>
    private void OnTriggerEnter2D(Collider2D collider)
    {
        Despawn();
        StartCoroutine(Respawn(RespawnTimer));
    }

    /// <summary>
    /// Disables the object.
    /// </summary>
    private void Despawn()
    {
        SetEnabled(false);
    }

    /// <summary>
    /// Reenables the object after a delay.
    /// </summary>
    /// <param name="delay">The amount in seconds to wait before respawning.</param>
    /// <returns>IEnumerator</returns>
    private IEnumerator Respawn(float delay)
    {
        yield return new WaitForSeconds(delay);
        SetEnabled(true);
    }
}
