using Game.Types;
using Godot;

namespace Game;

[GlobalClass]
public partial class InventorySlot : MenuButton
{
    [Export]
    public Label ItemNameLabel { get; private set; }

    protected int _index;

    public override void _Ready()
    {
        Inventory inv = GameManager.Instance.Player.Inventory;
        Hotbar hotbar = GameManager.Instance.Player.Hotbar;
        ItemTooltip tooltip = GameManager.Instance.ItemTooltip;

        GetPopup().IdPressed += (id) =>
        {

            if (id == Constants.ActionIds.ItemEquipId)
            {
                if (hotbar.IsFull()) return;

                inv.Move(_index, hotbar);
            }
            else if (id == Constants.ActionIds.ItemDeleteId)
            {
                inv.RemoveAt(_index);
            }
        };

        MouseEntered += () =>
        {
            GunData data = inv[_index];

            if (data == null) return;

            tooltip.Target = this;
            tooltip.Display(data);
        };

        MouseExited += tooltip.Hide;
    }

    public virtual void Init(int index)
    {
        _index = index;
        ItemNameLabel.Text = "";
        PopupMenu popup = GetPopup();
        popup.AddItem("Equip", Constants.ActionIds.ItemEquipId);
        popup.AddItem("Delete", Constants.ActionIds.ItemDeleteId);
    }

    public void UpdateData(GunData data)
    {
        if (data == null)
        {
            Disabled = true;
            ItemNameLabel.Text = "";
            return;
        }
        Disabled = true;
        Color color = Constants.Colors.RarityColors[data.Rarity];
        ItemNameLabel.AddThemeColorOverride("font_color", color);
        ItemNameLabel.Text = data.WeaponName;
    }

    public void RemoveData()
    {
        Disabled = true;
        ItemNameLabel.Text = "";
    }
}
