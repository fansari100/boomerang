using UnityEngine;

namespace Enemy
{
    public class EnemyRenderer : EnemyComponent
    {
        [SerializeField] private Animator Animator;

        void Update()
        {
            SetAnimationDirection(Components.MovementController.Destination - transform.position);
        }

        private void SetAnimationDirection(Vector3 direction)
        {
            float angle = Vector3.SignedAngle(direction.normalized, Vector3.right, Vector3.back);
            switch (angle)
            {
                case float n when n >= -45f && n <= 45f:
                    Animator.SetFloat("y", 0f);
                    Animator.SetFloat("x", 1f);
                    break;
                case float n when n > 45f && n < 135f:
                    Animator.SetFloat("y", 1f);
                    Animator.SetFloat("x", 0f);
                    break;
                case float n when n >= 135f || n <= -135f:
                    Animator.SetFloat("y", 0f);
                    Animator.SetFloat("x", -1f);
                    break;
                case float n when (n > -135f && n < -45f):
                    Animator.SetFloat("y", -1f);
                    Animator.SetFloat("x", 0f);
                    break;
            }
        }
    }
}