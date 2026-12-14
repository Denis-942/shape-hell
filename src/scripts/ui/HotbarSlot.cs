using Game.Types;
using Godot;
using System;

namespace Game;

[GlobalClass]
public partial class HotbarSlot : InventorySlot
{
    public static event Action<int> SelectedIndexChanged;

    public static int SelectedIndex
    {
        get => SelectedIndex;
        private set
        {
            SelectedIndex = value;
            SelectedIndexChanged?.Invoke(value);
        }
    }

    [Export]
    private Sprite2D _slotBorder;

    public bool IsSelected { get; private set; } = false;

    public override void _Ready()
    {
        Inventory inv = GameManager.Instance.Player.Inventory;
        Hotbar hotbar = GameManager.Instance.Player.Hotbar;
        ItemTooltip tooltip = GameManager.Instance.ItemTooltip;

        GetPopup().IdPressed += (id) =>
        {

            if (id == Constants.ActionIds.ItemUnequipId)
            {
                if (hotbar.IsFull()) return;

                hotbar.Move(_index, inv);
            }
            else if (id == Constants.ActionIds.ItemDeleteId)
            {
                hotbar.RemoveAt(_index);
            }
        };

        MouseEntered += () =>
        {
            GunData data = hotbar[_index];

            if (data == null) return;

            tooltip.Target = this;
            tooltip.Display(data);
        };

        MouseExited += tooltip.Hide;

        SelectedIndexChanged += (index) =>
        {
            _slotBorder.Visible = index == _index;
        };

        _slotBorder.Hide();
    }

    public override void Init(int index)
    {
        _index = index;
        ItemNameLabel.Text = "";
        PopupMenu popup = GetPopup();
        popup.AddItem("Unequip", Constants.ActionIds.ItemUnequipId);
        popup.AddItem("Delete", Constants.ActionIds.ItemDeleteId);
    }

    public void Select()
    {
        SelectedIndex = _index;
    }
}
