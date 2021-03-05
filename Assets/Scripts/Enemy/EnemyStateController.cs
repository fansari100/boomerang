using UnityEngine;

namespace Enemy
{
    public class EnemyStateController : EnemyComponent
    {
        [SerializeField] private Animator Animator;

        /// <summary>
        /// Delegate for the enemy's OnStateUpdate action.
        /// </summary>
        public delegate void StateUpdate();

        /// <summary>
        /// Enum values for the enemy's different states:
        /// Idle - default.
        /// Move - State for following the player.
        /// Attack - State for attacking the player.
        /// </summary>
        public enum State
        {
            Idle,
            Move,
            Attack,
            Death
        }

        /// <summary>
        /// Gets/Sets the enemy's StateUpdate delegate.
        /// </summary>
        /// <value></value>
        public StateUpdate OnStateUpdate {get; private set;} 

        /// <summary>
        /// Gets/Sets the enemy's current EnemyState.State.
        /// </summary>
        /// <value></value>
        public State CurrentState {get; set;}

        /// <summary>
        /// Handles the update logic during the Move state.
        /// </summary>
        protected virtual void OnStateUpdateMove() {}

        /// <summary>
        /// Handles the update logic during the Idle state.
        /// </summary>
        protected virtual void OnStateUpdateIdle() {}

        /// <summary>
        /// Handles the update logic during the Attack state.
        /// </summary>
        protected virtual void OnStateUpdateAttack() {}

        /// <summary>
        /// Handles the update logic during the Death state.
        /// </summary>
        protected virtual void OnStateUpdateDeath() {}

        /// <summary>
        /// Sets the enemy's state. Called during animation keyframe events.
        /// </summary>
        /// <param name="state"></param>
        private void SetState(EnemyStateController.State state)
        {
            CurrentState = state;
        }

        /// <summary>
        /// Updates the enemy's animator.
        /// </summary>
        private void UpdateAnimator()
        {
            Animator.SetInteger("state", (int)CurrentState);
            //SetAnimationDirection(Destination - transform.position);
        }

        private void UpdateStateBehavior()
        {
            switch(CurrentState)
            {
                case EnemyStateController.State.Idle:
                    OnStateUpdate = OnStateUpdateIdle;
                    break;
                case EnemyStateController.State.Move:
                    OnStateUpdate = OnStateUpdateMove;
                    break;
                case EnemyStateController.State.Attack:
                    OnStateUpdate = OnStateUpdateAttack;
                    break;
                case EnemyStateController.State.Death:
                    OnStateUpdate = OnStateUpdateDeath;
                    break;
            }
        }

        private void Start() {}

        private void Update()
        {
            UpdateStateBehavior();
            UpdateAnimator();
        }
    }
}