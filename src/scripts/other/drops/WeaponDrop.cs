using Godot;
using Game.Enums;
using Game.Interfaces;
using Utils.Types;

namespace Game.Types;

[GlobalClass]
public partial class WeaponDrop : Drop
{
    public GunData Data { get; set; }

    public WeaponDrop()
    {
        Ready += () =>
        {
            Mesh.MaterialOverlay = new StandardMaterial3D()
            {
                AlbedoColor = Constants.Colors.RarityColors[Data.Rarity]
            };
        };
    }

    public override void Collect()
    {
        Inventory inv = GameManager.Instance.Player.Inventory;
        if (inv.IsFull()) return;
        Data.Ammo = Data.MaxAmmo;
        inv.Add(Data);
        QueueFree();
    }
}
