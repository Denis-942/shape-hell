using Godot;
using System;
using Game.Interfaces;
using Utils.Types;
using Game.Enums;
using Game.Types;

namespace Game;

[GlobalClass]
public partial class Player : CharacterBody3D, IHasHealth, IDamageable, IHasLevel
{
    private const float CameraZoomSensitivity = 2.0f;
    private const float MaxCameraZoom = 20.0f;
    private const float MinCameraZoom = 10.0f;

    [Export]
    private float _baseMaxHealth = 100.0f;
    [Export]
    private Area3D _itemCollectionArea;
    [Export]
    public Node3D Orientation { get; private set; }
    [Export]
    public Camera3D Camera { get; private set; }
    [Export]
    private Node3D _hand;

    private PlayerController _controller;

    public event Action Died;

    public Notifying<float> Health { get; private set; }
    public Scalable<float, int> MaxHealth { get; private set; }
    public Level Level { get; private set; } = new(1);

    public Inventory Inventory { get; private set; } = new(64); // NOTE temporary capacity

    public Hotbar Hotbar { get; private set; } = new(4); // NOTE temporary capacity

    public HealthState HealthState { get; private set; }

    private float _passiveHealthRegenMinHealPercentage = 0.02f;
    private float _passiveHealthRegenMaxHealPercentage = 0.10f;
    private float _passiveHealthRegenMinCooldown = 1.0f;
    private float _passiveHealthRegenMaxCooldown = 5.0f;
    private double _passiveHealthRegenTimer;
    private int _passiveHealthRegenCount = 0;

    private Gun _equippedWeapon;


    public override void _Ready()
    {
        _controller = new(this);
        // NOTE temporary scaling function
        MaxHealth = new(_baseMaxHealth, Level.Value, (b, s) => b * (1.0f + (s - 1) * 0.15f));
        Health = new(MaxHealth.Scaled);
        Level.Changed += (newValue) => MaxHealth.Scalar = newValue;
        ConnectEvents();
        ConnectGameEvents();
    }


    public override void _Process(double delta)
    {
        HandleWeapon();
        HandlePassiveHealthRegen(delta);
        HandleZoom();
        HandleHotbar();
    }

    public override void _PhysicsProcess(double delta)
    {
        _controller.PhysicsProcess(delta);
        ApplyGravity(delta);
        MoveAndSlide();
    }

    public void TakeDamage(float amount)
    {
        Health.Value -= amount;
        if (Health.Value <= 0) Die();
        _passiveHealthRegenTimer = _passiveHealthRegenMaxCooldown;
    }

    public void Die()
    {
        if (HealthState == HealthState.Dead) return;
        HealthState = HealthState.Dead;
        Died?.Invoke();
    }

    private void ConnectEvents()
    {
        _itemCollectionArea.BodyEntered += OnItemCollectionAreaBodyEntered;
        Hotbar.WeaponEquipped += OnHotbarWeaponEquipped;
        Hotbar.WeaponUnequipped += OnHotbarWeaponUnequipped;
    }

    private void ConnectGameEvents()
    {
        GameManager game = GameManager.Instance;
        game.GameStarted += () =>
        {
            Camera.Current = true;
            HealthState = HealthState.Alive;
        };
        game.GameExited += () => Camera.Current = false;
    }

    private void HandleWeapon()
    {
        if (_equippedWeapon == null) return;

        if (Input.IsActionPressed("use_primary"))
        {
            if (_equippedWeapon.Data.Ammo == 0) _equippedWeapon.Reload();
            _equippedWeapon.Shoot();
        }
        // else if (Input.IsActionJustReleased("use_primary"))
        // {
        //     _equippedWeapon.StopShooting();
        // }
        else if (Input.IsActionJustPressed("reload"))
        {
            _equippedWeapon.Reload();
        }
    }

    private void HandleHotbar()
    {
        if (Input.IsActionJustPressed("equip_slot_1"))
        {
            if (Hotbar[0] != null) Hotbar.EquipWeapon(0);
        }
        else if (Input.IsActionJustPressed("equip_slot_2"))
        {
            if (Hotbar[1] != null) Hotbar.EquipWeapon(1);
        }
        else if (Input.IsActionJustPressed("equip_slot_3"))
        {
            if (Hotbar[2] != null) Hotbar.EquipWeapon(2);
        }
        else if (Input.IsActionJustPressed("equip_slot_4"))
        {
            if (Hotbar[3] != null) Hotbar.EquipWeapon(3);
        }
        else if (Input.IsActionJustPressed("unequip"))
        {
            Hotbar.UnequipWeapon();
        }
    }


    private void HandlePassiveHealthRegen(double delta)
    {
        if (Health >= MaxHealth.Scaled) return;

        _passiveHealthRegenTimer -= delta;
        if (_passiveHealthRegenTimer <= 0.0)
        {
            // declare variables with shortened names
            int count = _passiveHealthRegenCount;
            float minCooldown = _passiveHealthRegenMinCooldown;
            float maxCooldown = _passiveHealthRegenMaxCooldown;
            float minRegenPercentage = _passiveHealthRegenMinHealPercentage;
            float maxRegenPercentage = _passiveHealthRegenMaxHealPercentage;

            // calculate the healing percentage
            float healPercentage = Mathf.Min(minRegenPercentage + (0.01f * count), maxRegenPercentage);

            // heal player using the calculated heal percentage
            Health.Value += healPercentage * MaxHealth.Scaled;

            // reset timer with a value shorter than the last
            _passiveHealthRegenTimer = Mathf.Max(maxCooldown - (1.0f * count), minCooldown);

            // increment the heal count
            _passiveHealthRegenCount++;
        }
    }

    private void HandleZoom()
    {
        if (Input.IsActionJustPressed("zoom_in"))
        {
            Camera.Position = Camera.Position with
            {
                Z = Mathf.Max(Camera.Position.Z - CameraZoomSensitivity, MinCameraZoom)
            };
        }
        else if (Input.IsActionJustPressed("zoom_out"))
        {
            Camera.Position = Camera.Position with
            {
                Z = Mathf.Min(Camera.Position.Z + CameraZoomSensitivity, MaxCameraZoom)
            };
        }
    }

    private void OnItemCollectionAreaBodyEntered(Node3D body)
    {
        if (body is Drop drop)
        {
            drop.Collect();
        }
    }

    private void OnHotbarWeaponEquipped(GunData data)
    {
        // destroy all children inside the players hand
        foreach (Node node in _hand.GetChildren())
        {
            node.QueueFree();
        }
        // add the gun to the players hand and reset its position and rotation
        Gun gun = data.GunScene.Instantiate<Gun>();
        gun.Data = data;
        _hand.AddChild(gun);
        gun.Position = Vector3.Zero;
        gun.Rotation = Vector3.Zero;
        _equippedWeapon = gun;
    }

    private void OnHotbarWeaponUnequipped(GunData data)
    {
        // destroy all children inside the players hand
        foreach (Node node in _hand.GetChildren())
        {
            node.QueueFree();
        }
        _equippedWeapon = null;
    }


    private void ApplyGravity(double delta)
    {
        float gravity = (float)ProjectSettings.GetSetting("physics/3d/default_gravity");
        Velocity = Velocity with { Y = Velocity.Y - gravity * (float)delta };
    }
}
