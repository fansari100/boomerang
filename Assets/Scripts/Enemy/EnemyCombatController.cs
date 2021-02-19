using UnityEngine;

namespace Enemy
{
    public class EnemyCombatController : EnemyComponent
    {
        private void OnTriggerEnter2D(Collider2D collider)
        {
            Components.StateController.CurrentState = EnemyStateController.State.Death;
        }
    }
}
