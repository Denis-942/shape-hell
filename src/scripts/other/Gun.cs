using Godot;
using Game.Types;
using System;
using System.Threading.Tasks;

namespace Game;

[GlobalClass]
public partial class Gun : Node3D
{
    public event Action<int> AmmoAmountChanged;

    public GunData Data { get; set; }

    private double _timer = 0.0f;
    private bool _shooting = false;
    private bool _reloading = false;


    public override void _Process(double delta)
    {
        if (_timer > 0.0) _timer -= delta;

        if (_timer <= 0.0)
        {
            if (CanShoot())
            {
                Shoot();
            }
        }
    }

    private async void Shoot()
    {
        _shooting = true;
        switch (Data.FireType)
        {
            case Game.Enums.FireType.Single:
                Fire();
                Data.Ammo -= 1;
                AmmoAmountChanged?.Invoke(Data.Ammo);
                break;
            case Game.Enums.FireType.Burst:
                Fire();
                for (int i = 0; i < Mathf.Min(Data.BurstCount, Data.Ammo); i++)
                {
                    await Task.Delay((int)(Data.BurstInterval * 1000.0));
                    Fire();
                }
                break;
            case Game.Enums.FireType.Shotgun:
                for (int i = 0; i < Data.ShotCount; i++)
                {
                    Fire();
                }
                Data.Ammo -= 1;
                AmmoAmountChanged?.Invoke(Data.Ammo);
                break;
        }
        _shooting = false;
    }

    private void Fire()
    {
        HitscanEntry hitscan = new()
        {
            Damage = Data.Damage.Scaled,
            Pierce = Data.Pierce,
            OriginPoint = Position,
            MaxDistance = Data.BulletRange,
            Direction = GetRandomDirection()
        };

        HitscanAutoload.Instance.FireHitscan(hitscan);
    }

    public void StartShooting()
    {
        _shooting = true;
    }
    public void StopShooting()
    {
        _shooting = false;
    }

    public async void Reload()
    {
        if (Data.Ammo == 0 || _reloading) return;

        // check if player has ammo to reload
        Player player = GameManager.Instance.Player;
        int playerAmmoAmount = player.Inventory.GetAmmo(Data.AmmoType, Data.AmmoWeight);
        if (playerAmmoAmount == 0)
        {
            return;
        }

        _reloading = true;
        // _reloading = false; // how did i write this?
        await Task.Delay((int)(Data.ReloadTime * 1000.0));
        int ammoNeeded = Data.MaxAmmo - Data.Ammo;

        int ammoAdded = Mathf.Min(playerAmmoAmount, ammoNeeded);

        Data.Ammo += ammoAdded;

        player.Inventory.RemoveAmmo(ammoAdded, Data.AmmoType, Data.AmmoWeight);

        _reloading = false;
        AmmoAmountChanged?.Invoke(Data.Ammo);
    }

    private bool CanShoot()
    {
        return _timer <= 0.0f && Data.Ammo > 0 && _reloading == false && _shooting == false;
    }

    private Vector3 GetRandomDirection()
    {
        // get random angle using SpreadAngle from GunData
        double spread = GD.RandRange(-Data.SpreadAngle / 2.0, Data.SpreadAngle / 2.0);

        // return the random direction using the random spread based on current gun position and rotation
        return -GlobalBasis.Z.Rotated(Vector3.Up, (float)Mathf.DegToRad(spread));
    }
}
