using UnityEngine;

/// <summary>
/// Base Enemy Logic.
/// </summary>
public class Enemy : MonoBehaviour
{
    /// <summary>
    /// Enum values for the enemy's different states:
    /// Idle - default.
    /// Move - State for following the player.
    /// Attack - State for attacking the player.
    /// </summary>
    public enum EnemyState
    {
        Idle,
        Move,
        Attack,
        Death
    }

    /// <summary>
    /// Delegate for the enemy's OnStateUpdate action.
    /// </summary>
    public delegate void StateUpdate();

    [SerializeField] protected Animator Animator;
    [SerializeField] protected GameObject Player;
    [SerializeField] protected Rigidbody2D Rigidbody;
    [SerializeField] protected float MoveRadius;
    [SerializeField] protected float AttackRadius;
    [SerializeField] protected float MoveSpeed;
    [SerializeField] protected Enemy.EnemyState State;

    /// <summary>
    /// Gets/Sets the enemy's current target.
    /// </summary>
    /// <value></value>
    protected Vector3 Destination {get; set;}

    /// <summary>
    /// Gets/Sets the enemy's StateUpdate delegate
    /// </summary>
    /// <value></value>
    public StateUpdate OnStateUpdate {get; private set;}

    private void Start()
    {
        Destination = transform.position;
    }

    private void Update()
    {
        UpdateAnimator();
    }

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
    /// Moves the enemy to its destination.
    /// </summary>
    protected virtual void Move()
    {
        Vector3 direction = (Destination - transform.position).normalized;
        Vector3 newPosition = Vector3.MoveTowards(transform.position, Destination, MoveSpeed * Time.deltaTime);
        Rigidbody.MovePosition(newPosition);
    }

    /// <summary>
    /// Updates the enemy's animator.
    /// </summary>
    private void UpdateAnimator()
    {
        switch(State)
        {
            case Enemy.EnemyState.Idle:
                OnStateUpdate = OnStateUpdateIdle;
                break;
            case Enemy.EnemyState.Move:
                OnStateUpdate = OnStateUpdateMove;
                break;
            case Enemy.EnemyState.Attack:
                OnStateUpdate = OnStateUpdateAttack;
                break;
        }
        Animator.SetInteger("state", (int)State);
        SetAnimationDirection(Destination - transform.position);
    }

    /// <summary>
    /// Gets the distance between the enemy and the player.
    /// </summary>
    /// <returns>The distance magnitude in world units.</returns>
    protected float GetPlayerDistance()
    {
        float distance = (Player.transform.position - transform.position).magnitude;;
        /*
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Player.transform.position - transform.position, Mathf.Infinity, VisionMask);
        if (hit.collider.tag != "Player")
        {
            distance = float.MaxValue;
        }
        */
        return distance;
    }

    /// <summary>
    /// Sets the animator's x and y params based on the enemy's direction.
    /// </summary>
    /// <param name="direction"></param>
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

    /// <summary>
    /// Sets the enemy's state. Called during animation keyframe events.
    /// </summary>
    /// <param name="state"></param>
    private void SetState(Enemy.EnemyState state)
    {
        State = state;
    }
}