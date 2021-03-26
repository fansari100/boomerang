using UnityEngine;

namespace Enemy
{
    public class EnemyCombatController : EnemyComponent
    {
        private void OnTriggerStay2D(Collider2D collider)
        {
            Components.Stats.Health -= 50f;
            if (Components.Stats.Health == 0f)
            {
                Components.StateController.CurrentState = EnemyStateController.State.Death;
            }
        }

        private void Die()
        {
            Destroy(gameObject);
        }
    }
}
