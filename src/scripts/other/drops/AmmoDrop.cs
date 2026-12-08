using Godot;
using Game.Enums;

namespace Game.Types;

public struct AmmoEntry(int amount, AmmoType type, AmmoWeight weight)
{
    public int Amount = amount;
    public AmmoType Type = type;
    public AmmoWeight Weight = weight;
}

[GlobalClass]
public partial class AmmoDrop : DropObject<AmmoEntry>
{

}
