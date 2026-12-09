using Godot;
using System;
using Game;
using Game.Enums;

public class PlayerController(Player player)
{
    private readonly Player _player = player;

    [Export]
    private float _walkSpeed = 6.0f;
    [Export]
    private float _sprintSpeed = 10.0f;

    private Vector2 _inputDirection;

    private MoveState _moveState = MoveState.Idle;


    public void PhysicsProcess(double delta)
    {
        HandleMoveState();
        HandleOrientation();
        HandleMovement();
    }

    private void HandleMoveState()
    {
        _inputDirection = Input.GetVector("left", "right", "up", "down");
        if (_inputDirection == Vector2.Zero)
        {
            _moveState = MoveState.Idle;
        }
        else if (Input.IsActionPressed("sprint"))
        {
            _moveState = MoveState.Sprint;
        }
        else
        {
            _moveState = MoveState.Walk;
        }
    }

    private void HandleOrientation()
    {
        var spaceState = _player.GetWorld3D().DirectSpaceState;
        Vector2 mousePosition = _player.GetViewport().GetMousePosition();
        Vector3 origin = _player.Camera.ProjectRayNormal(mousePosition);
        Vector3 end = origin + _player.Camera.ProjectRayNormal(mousePosition) * 1000;
        // camera_detection layer
        uint layer = (uint)ProjectSettings.GetSetting("layer_names/3d_physics/layer_6");
        var query = PhysicsRayQueryParameters3D.Create(origin, end, layer);
        var dict = spaceState.IntersectRay(query);

        if (dict.Count != 0)
        {
            Vector3 position = (Vector3)dict["position"];
            _player.Orientation.LookAt(position);
            Vector3 rot = _player.Orientation.Rotation;
            _player.Orientation.Rotation = rot with { X = 0.0f };
        }
    }

    private void HandleMovement()
    {
        Vector3 vel = _player.Velocity;
        float rotationY = -(_player.Camera.GetParent() as Node3D).Rotation.Y;
        Vector2 inputDir = _inputDirection.Rotated(rotationY);

        float speedX = inputDir.X * GetSpeed();
        float speedZ = inputDir.Y * GetSpeed();

        _player.Velocity = new Vector3(speedX, vel.Y, speedZ);

        _player.MoveAndSlide();
    }

    private float GetSpeed()
    {
        switch (_moveState)
        {
            case MoveState.Idle: return 0.0f;
            case MoveState.Walk: return _walkSpeed;
            case MoveState.Sprint: return _sprintSpeed;
            default:
                GD.PushWarning("Not valid MoveState value");
                return 0.0f;
        }
    }
}
