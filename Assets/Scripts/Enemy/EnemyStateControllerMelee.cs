using UnityEngine;

namespace Enemy
{
    /// <summary>
    /// Controls basic melee enemy behavior.
    /// </summary>
    public class EnemyStateControllerMelee : EnemyStateController
    {
        [SerializeField] private GameObject Player;

        private void Start()
        {
            Player = GameObject.Find("Player");
        }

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
            else
            {
                Components.MovementController.Destination = new Vector3(9, 4, 0);
                Components.MovementController.Move();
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