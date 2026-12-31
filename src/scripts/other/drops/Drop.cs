using System;
using Game.Types;
using Godot;
using Utils.Types;
using Game.Interfaces;

namespace Game;

public abstract partial class Drop : RigidBody3D
{
    [Export]
    protected MeshInstance3D Mesh { get; set; }

    private float _despawnTimer = 60.0f;

    public override void _Ready()
    {
        if (Mesh == null)
        {
            GD.PushWarning(Utils.Constants.ErrorMessages.NULL_VARIABLE(nameof(Mesh), typeof(MeshInstance3D)));
        }
    }

    public override void _Process(double delta)
    {
        if (Mesh == null) return;

        Mesh.RotateY((float)delta * Mathf.Pi);
        _despawnTimer -= (float)delta;
        if (_despawnTimer <= 0.0f)
        {
            QueueFree();
        }
    }

    public abstract void Collect();
}
