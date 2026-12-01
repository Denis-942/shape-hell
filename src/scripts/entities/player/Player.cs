using Godot;
using System;
using Game.Interfaces;
using Utils.Types;

namespace Game;

[GlobalClass]
public partial class Player : CharacterBody3D, IHasHealth, IDamageable, IHasLevel
{
    [Export]
    private float _baseMaxHealth = 100.0f;

    [Export]
    private Area3D _itemCollectionArea;

    private PlayerController _controller;

    public event Action Died;

    public Notifying<float> Health { get; private set; }
    public Scalable<float, int> MaxHealth { get; private set; }
    public Level Level { get; private set; }

    public Inventory Inventory = new(1024); // NOTE temporary capacity


    public override void _Ready()
    {
        // NOTE temporary scaling function
        MaxHealth = new(_baseMaxHealth, Level.Value, (b, s) => b * s);
        Health = new(MaxHealth.Scaled);
        Level.Changed += (newValue) => MaxHealth.Scalar = newValue;
    }


    public override void _Process(double delta)
    {

    }

    public void TakeDamage(float amount)
    {
        Health.Value -= amount;
        if (Health.Value <= 0) Die();
    }

    public void Die()
    {
        Died?.Invoke();
    }

}
