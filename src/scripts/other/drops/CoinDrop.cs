using Godot;

namespace Game.Types;

[GlobalClass]
public partial class CoinDrop : Drop
{
    public int Amount { get; set; }

    public override void Collect()
    {
        // TODO: add coins
        // GameManager.Instance.Player.Inventory

        QueueFree();
    }
}
