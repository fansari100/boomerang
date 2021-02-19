using UnityEngine;

namespace Enemy
{
    /// <summary>
    /// Controls basic melee enemy behavior.
    /// </summary>
    public class EnemyStateControllerMelee : EnemyStateController
    {
        [SerializeField] private EnemyMovementController MovementController;
        [SerializeField] private EnemyStats Stats;
        [SerializeField] private GameObject Player;

        protected override void OnStateUpdateIdle()
        {
            float distance = (Player.transform.position - transform.position).magnitude;
            if (distance <= Stats.AttackRadius)
            {
                MovementController.Destination = Player.transform.position;
                CurrentState = EnemyStateController.State.Attack;
            }
            else if (distance <= Stats.MoveRadius)
            {
                MovementController.Destination = Player.transform.position;
                CurrentState = EnemyStateController.State.Move;
            }
        }

        protected override void OnStateUpdateMove()
        {
            float distance = (Player.transform.position - transform.position).magnitude;
            if (distance <= Stats.AttackRadius)
            {
                MovementController.Destination = Player.transform.position;
                CurrentState = EnemyStateController.State.Attack;
            }
            else if (distance <= Stats.MoveRadius)
            {
                MovementController.Destination = Player.transform.position;
                MovementController.Move();
            }
            else
            {
                CurrentState = EnemyStateController.State.Idle;
            }
        }
    }
}