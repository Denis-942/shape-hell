using Godot;
using Game.Enums;

namespace Game.Types;

[GlobalClass]
public partial class WeaponDrop : Drop
{
    public GunData Data { get; set; }

    public override void Collect()
    {
        GD.Print("collecting weapon");
        Inventory inv = GameManager.Instance.Player.Inventory;
        if (inv.IsFull()) return;
        inv.Add(Data);
        QueueFree();
        GD.Print("weapon collected");
    }
}
