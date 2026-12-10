using Game.Types;
using System;
using System.Collections.Generic;
using Godot;

namespace Game;

public class Hotbar(int capacity) : Storage<GunData>(capacity)
{
    public event Action<GunData> WeaponEquipped;
    public event Action<GunData> WeaponUnequipped;

    public GunData CurrentWeapon { get; private set; } = null;

    public void EquipWeapon(int index)
    {
        if (!Utils.Functions.IsIndexValid(index, _slots))
        {
            GD.PushWarning(Utils.Constants.ErrorMessages.INDEX_OUT_OF_BOUNDS(index, _slots));
            return;
        }
        CurrentWeapon = _slots[index];
        WeaponEquipped?.Invoke(CurrentWeapon);
    }

    public void UnequipWeapon()
    {
        GunData weapon = CurrentWeapon;
        CurrentWeapon = null;
        WeaponUnequipped?.Invoke(weapon);
    }

    public bool HasEquippedWeapon()
    {
        return CurrentWeapon != null;
    }
}
