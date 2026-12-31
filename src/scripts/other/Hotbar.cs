using Game.Types;
using System;
using System.Collections.Generic;
using Godot;

namespace Game;

public class Hotbar : Storage<GunData>
{
    public event Action<GunData> WeaponEquipped;
    public event Action<GunData> WeaponUnequipped;

    public GunData CurrentWeapon { get; private set; } = null;

    private int _currentWeaponIndex = -1;

    public Hotbar(int capacity) : base(capacity)
    {
        SlotUpdated += (int index, GunData data) =>
        {
            if (index == _currentWeaponIndex && data == null) UnequipWeapon();
        };
    }

    public void EquipWeapon(int index)
    {
        if (!Utils.Functions.IsIndexValid(index, _slots.Length - 1))
        {
            GD.PushWarning(Utils.Constants.ErrorMessages.INDEX_OUT_OF_BOUNDS(index, _slots));
            return;
        }
        CurrentWeapon = _slots[index];
        _currentWeaponIndex = index;
        WeaponEquipped?.Invoke(CurrentWeapon);
    }

    public void UnequipWeapon()
    {
        if (!HasEquippedWeapon()) return;
        GunData weapon = CurrentWeapon;
        CurrentWeapon = null;
        _currentWeaponIndex = -1;
        WeaponUnequipped?.Invoke(weapon);
    }

    public bool HasEquippedWeapon()
    {
        return CurrentWeapon != null;
    }
}
