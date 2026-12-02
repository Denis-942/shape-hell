using Godot;
using System;
using Game.Interfaces;
using Utils.Types;
using Game.Types;
using System.Linq;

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
    private float _speed;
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
    public Level Level { get; private set; }

    private Dice<GunData> _raritySet;
    private Player _player;
    private bool _playerInAttackArea = false;
    private float _attackTimer = 0.0f;


    public override void _Ready()
    {
        _player = GameManager.Instance.Player;

        // INFO temporary scaling functions
        MaxHealth = new(_baseMaxHealth, Level.Value, (b, s) => b * s);
        Damage = new(_baseDamage, Level.Value, (b, s) => b * s);

        Health = new(MaxHealth.Scaled);
        Level.Changed += (newValue) =>
        {
            MaxHealth.Scalar = newValue;
            Damage.Scalar = newValue;
        };

        _raritySet = new(_raritySetData.ToDictionary());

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
        if (Position.DistanceTo(Vector3.Zero) >= 100.0f)
        {
            Die(); // die when too far away, cuz theres no walls on the map yet
        }

        Vector3 direction = Vector3.Zero;
        if (!_playerInAttackArea)
        {
            direction = Position.DirectionTo(_player.Position);
        }
        // cool ass keyword, stupidly rare microsoft W
        Velocity = Position with { X = direction.X * _speed, Z = direction.Z * _speed };
        LookAt(_player.Position);
        MoveAndSlide();
    }

    private bool CanAttackPlayer()
    {
        return _attackTimer <= 0.0f && _playerInAttackArea;
    }

    private void AttackPlayer()
    {
        _attackTimer = _attackDelay;
        // TODO: add logic for attacking player
    }

    public void TakeDamage(float amount)
    {
        Health.Value -= amount;
        if (Health.Value <= 0) Die();
    }

    public void Die()
    {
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
            _playerInAttackArea = true;
        }
    }

    private void OnAttackAreaBodyExited(Node3D body)
    {
        if (body is Player)
        {
            _playerInAttackArea = false;
        }
    }
}
