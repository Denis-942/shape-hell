using System;
using Game.Types;
using Godot;
using Utils.Types;
using Game.Interfaces;

namespace Game;

public abstract partial class Drop : RigidBody3D
{
    [Export]
    private MeshInstance3D _mesh;

    private float _despawnTimer = 60.0f;

    public override void _Ready()
    {
        if (_mesh == null)
        {
            GD.PushWarning(Utils.Constants.ErrorMessages.NULL_VARIABLE(nameof(_mesh), typeof(MeshInstance3D)));
        }
    }

    public override void _Process(double delta)
    {
        if (_mesh == null) return;

        _mesh.RotateY((float)delta * Mathf.Pi);
        _despawnTimer -= (float)delta;
        if (_despawnTimer <= 0.0f)
        {
            QueueFree();
        }
    }

    public abstract void Collect();
}
