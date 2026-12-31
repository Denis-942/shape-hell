using Godot;
using Game.Enums;

namespace Game.Types;

[GlobalClass]
public partial class AmmoDrop : Drop
{
    public int Amount { get; set; }
    public AmmoType Type { get; set; }
    public AmmoWeight Weight { get; set; }

    public override void Collect()
    {
        GameManager.Instance.Player.Inventory.AddAmmo(Amount, Type, Weight);
        QueueFree();
    }
}
