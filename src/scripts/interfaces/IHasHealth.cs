using Godot;
using System;
using Utils.Types;

namespace Game.Interfaces;

public interface IHasHealth
{

    public Scalable<float, int> MaxHealth { get; }
    public Notifying<float> Health { get; }
    public Enums.HealthState HealthState { get; }
}
