using Godot;
using System;
using Game.Interfaces;
using Utils.Types;
using Game.Types;
using System.Linq;
using Game.Enums;

namespace Game;

[GlobalClass]
public partial class Enemy : CharacterBody3D, IHasHealth, IDamageable, IHasLevel
{
    [Export]
    private Godot.Collections.Dictionary<GunData, float> _raritySetData;
    [Export]
    private float _baseMaxHealth = 100.0f;
    [Export]
    private float _baseDamage;
    [Export]
    private float _attackDelay;
    [Export]
    public float Speed { get; private set; }
    [Export]
    private Area3D _attackArea;
    [Export]
    private MeshInstance3D _mesh;
    [Export]
    private Color _color;

    private EnemyController _controller;

    public event Action Died;

    public Notifying<float> Health { get; private set; }
    public Scalable<float, int> MaxHealth { get; private set; }
    public Scalable<float, int> Damage { get; private set; }
    public Level Level { get; private set; } = new();
    public HealthState HealthState { get; private set; } = HealthState.Alive;
    public bool IsPlayerInAttackArea { get; private set; } = false;

    private Dice<GunData> _raritySet;
    private Player _player;
    private float _attackTimer = 0.0f;


    public override void _Ready()
    {
        _player = GameManager.Instance.Player;
        _controller = new(this);

        // INFO temporary scaling functions
        MaxHealth = new(_baseMaxHealth, Level.Value, (b, s) => b * (1.0f + (s - 1) * 0.2f));
        Health = new(MaxHealth.Scaled);


        Damage = new(_baseDamage, Level.Value, (b, s) => b * (1.0f + (s - 1) * 0.25f));


        Level.Changed += (newValue) =>
        {
            MaxHealth.Scalar = newValue;
            Damage.Scalar = newValue;
        };

        // _raritySet = new(_raritySetData.ToDictionary());

        _attackArea.BodyEntered += OnAttackAreaBodyEntered;
        _attackArea.BodyExited += OnAttackAreaBodyExited;

        InitVisuals();
    }


    public override void _Process(double delta)
    {
        _attackTimer -= (float)delta;
        if (CanAttackPlayer())
        {
            AttackPlayer();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        _controller.PhysicsProcess(delta);
    }

    private bool CanAttackPlayer()
    {
        return _attackTimer <= 0.0f && IsPlayerInAttackArea;
    }

    private void AttackPlayer()
    {
        _player.TakeDamage(Damage.Scaled);
        _attackTimer = _attackDelay;
    }

    public void TakeDamage(float amount)
    {
        Health.Value -= amount;
        if (Health.Value <= 0) Die();
    }

    public void Die()
    {
        if (HealthState == HealthState.Dead) return;
        HealthState = HealthState.Dead;
        QueueFree();
        Died?.Invoke();
    }

    private void InitVisuals()
    {
        // the lsp recommended this "simplified" syntax, interesting
        var mat = new StandardMaterial3D { AlbedoColor = _color.Darkened(0.1f) };
        _mesh.MaterialOverride = mat;
        Health.Changed += (value) =>
        {
            // TODO: simplify this shit pile of math
            mat.AlbedoColor = _color.Darkened(0.1f + (0.5f * (1.0f - (value / MaxHealth.Scaled))));
        };
    }

    private void OnAttackAreaBodyEntered(Node3D body)
    {
        if (body is Player)
        {
            IsPlayerInAttackArea = true;
        }
    }

    private void OnAttackAreaBodyExited(Node3D body)
    {
        if (body is Player)
        {
            IsPlayerInAttackArea = false;
        }
    }
}
