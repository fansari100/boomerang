using UnityEngine;

namespace Enemy
{
    public class EnemyComponents : MonoBehaviour
    {
        public EnemyRenderer Renderer;
        public EnemyCombatController CombatController;
        public EnemyStateController StateController;
        public EnemyMovementController MovementController;
        public EnemyStats Stats;
    }
}