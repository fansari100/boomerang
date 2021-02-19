using UnityEngine;

namespace Enemy
{
    /// <summary>
    /// Behavior script run by the Animator state machine
    /// </summary>
    public class EnemyStateMachineBehavior : StateMachineBehaviour
    {
        EnemyStateController StateController;
        
        /// <summary>
        /// Called on the first Update frame when a state machine evaluate this state.
        /// </summary>
        /// <param name="animator">The animator attached to the game object.</param>
        /// <param name="stateInfo">The animator state information object.</param>
        /// <param name="layerIndex">The animator state layer.</param>
        override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            StateController = animator.GetComponent<EnemyStateController>();
        }

        /// <summary>
        /// Called on the last update frame when a state machine evaluate this state.
        /// </summary>
        /// <param name="animator">The animator attached to the game object.</param>
        /// <param name="stateInfo">The animator state information object.</param>
        /// <param name="layerIndex">The animator state layer.</param>
        override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {}

        /// <summary>
        /// Called at each Update frame except for the first and last frame.
        /// </summary>
        /// <param name="animator">The animator attached to the game object.</param>
        /// <param name="stateInfo">The animator state information object.</param>
        /// <param name="layerIndex">The animator state layer.</param>
        override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            StateController.OnStateUpdate();
        }
    }
}