using Godot;

namespace Game;

public class EnemyController(Enemy enemy)
{
    private readonly Enemy _enemy = enemy;


    public void PhysicsProcess(double delta)
    {
        HandleMovement();
    }


    private void HandleMovement()
    {
        if (_enemy.Position.DistanceTo(Vector3.Zero) >= 100.0f)
        {
            _enemy.Die(); // die when too far away, cuz theres no walls on the map yet
        }

        Vector3 direction = Vector3.Zero;
        if (!_enemy.IsPlayerInAttackArea)
        {
            direction = _enemy.Position.DirectionTo(GameManager.Instance.Player.Position);
        }
        float speedX = direction.X * _enemy.Speed;
        float speedZ = direction.Z * _enemy.Speed;

        // cool ass keyword, stupidly rare microsoft W
        _enemy.Velocity = _enemy.Velocity with { X = speedX, Z = speedZ };
        _enemy.LookAt(GameManager.Instance.Player.Position);
        _enemy.MoveAndSlide();
    }
}
