/// <summary>
/// Controls basic melee enemy behavior.
/// </summary>
public class EnemyMelee : Enemy
{
    protected override void OnStateUpdateIdle()
    {
        float distance = GetPlayerDistance();
        if (distance <= AttackRadius)
        {
            Destination = Player.transform.position;
            State = Enemy.EnemyState.Attack;
        }
        else if (distance <= MoveRadius)
        {
            Destination = Player.transform.position;
            State = Enemy.EnemyState.Move;
        }
    }

    protected override void OnStateUpdateMove()
    {
        float distance = GetPlayerDistance();
        if (distance <= AttackRadius)
        {
            Destination = Player.transform.position;
            State = Enemy.EnemyState.Attack;
        }
        else if (distance <= MoveRadius)
        {
            Destination = Player.transform.position;
            Move();
        }
        else
        {
            State = Enemy.EnemyState.Idle;
        }
    }
}