using UnityEngine;

namespace Enemy
{
    /// <summary>
    /// Controls basic melee enemy behavior.
    /// </summary>
    public class EnemyStateControllerMelee : EnemyStateController
    {
        [SerializeField] private GameObject Player;

        protected override void OnStateUpdateIdle()
        {
            float distance = (Player.transform.position - transform.position).magnitude;
            if (distance <= Components.Stats.AttackRadius)
            {
                Components.MovementController.Destination = Player.transform.position;
                CurrentState = EnemyStateController.State.Attack;
            }
            else if (distance <= Components.Stats.MoveRadius)
            {
                Components.MovementController.Destination = Player.transform.position;
                CurrentState = EnemyStateController.State.Move;
            }
        }

        protected override void OnStateUpdateMove()
        {
            float distance = (Player.transform.position - transform.position).magnitude;
            if (distance <= Components.Stats.AttackRadius)
            {
                Components.MovementController.Destination = Player.transform.position;
                CurrentState = EnemyStateController.State.Attack;
            }
            else if (distance <= Components.Stats.MoveRadius)
            {
                Components.MovementController.Destination = Player.transform.position;
                Components.MovementController.Move();
            }
            else
            {
                CurrentState = EnemyStateController.State.Idle;
            }
        }
    }
}