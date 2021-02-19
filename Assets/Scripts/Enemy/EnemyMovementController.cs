using UnityEngine;

namespace Enemy
{
    public class EnemyMovementController : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D Rigidbody;
        [SerializeField] private EnemyStats Stats;

        /// <summary>
        /// Gets/Sets the enemy's current target.
        /// </summary>
        /// <value></value>
        public Vector3 Destination {get; set;}

        /// <summary>
        /// Moves the enemy to its destination.
        /// </summary>
        public void Move()
        {
            Vector3 direction = (Destination - transform.position).normalized;
            Vector3 newPosition = Vector3.MoveTowards(transform.position, Destination, Stats.MoveSpeed * Time.deltaTime);
            Rigidbody.MovePosition(newPosition);
        }

        private void Start()
        {
            Destination = transform.position;
        }
    }
}