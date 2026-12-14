using Godot;
using System;
using System.Collections.Generic;
using Game.Enums;
using Game.Types;

namespace Game;

public class Inventory(int capacity) : Storage<GunData>(capacity)
{
    public event Action AmmoAmountChanged;

    private Dictionary<(AmmoType, AmmoWeight), int> _ammoDict = new();

    public void SetAmmo(int amount, AmmoType type, AmmoWeight weight)
    {
        if (!_ammoDict.ContainsKey((type, weight)))
        {
            _ammoDict.Add((type, weight), Mathf.Max(amount, 0));
        }
        else
        {
            _ammoDict[(type, weight)] = Mathf.Max(amount, 0);
        }
        AmmoAmountChanged?.Invoke();
    }

    public void AddAmmo(int amount, AmmoType type, AmmoWeight weight)
    {
        if (!_ammoDict.ContainsKey((type, weight)))
        {
            _ammoDict.Add((type, weight), Mathf.Max(amount, 0));
        }
        else
        {
            _ammoDict[(type, weight)] += amount;
        }
        AmmoAmountChanged?.Invoke();
    }

    public void RemoveAmmo(int amount, AmmoType type, AmmoWeight weight)
    {
        if (!_ammoDict.ContainsKey((type, weight)))
        {
            return;
        }
        else
        {
            _ammoDict[(type, weight)] = Mathf.Max(_ammoDict[(type, weight)] - amount, 0);
        }
        AmmoAmountChanged?.Invoke();
    }

    public int GetAmmo(AmmoType type, AmmoWeight weight)
    {
        if (_ammoDict.ContainsKey((type, weight)))
        {
            return _ammoDict[(type, weight)];
        }
        else
        {
            return 0;
        }
    }
}
