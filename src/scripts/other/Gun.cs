using Godot;
using Game.Types;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Game;

[GlobalClass]
public partial class Gun : Node3D
{
    public GunData Data { get; set; }

    private double _timer = 0.0f;
    private bool _shooting = false;
    private bool _reloading = false;

    private Queue<(HitscanEntry entry, ulong timePoint)> _shotQueue = new(1024 * 2);

    private bool _isShooting = false;


    public override void _Ready()
    {
        // AmmoAmountChanged += (int amount) => GD.Print(amount);
    }

    public override void _Process(double delta)
    {
        if (_timer > 0.0) _timer -= delta;

        // if (_timer <= 0.0)
        // {
        //     if (CanShoot() && _shooting)
        //     {
        //         Shoot();
        //     }
        // }

        while (_shotQueue.Count > 0)
        {
            if (_shotQueue.Peek().timePoint > Time.GetTicksMsec()) return;

            (HitscanEntry entry, ulong timePoint) = _shotQueue.Dequeue();

            // for brust wepaons to fix the position and direction not updating since the first fired shot from the burst
            if (Data.FireType == Enums.FireType.Burst)
            {
                entry.OriginPoint = GlobalPosition;
                entry.Direction = GetRandomDirection();
            }


            if (Data.FireType != Enums.FireType.Shotgun) Data.Ammo--;
            Fire(entry);
        }

        _isShooting = false;
    }

    public void Shoot()
    {
        if (!CanShoot()) return;

        _isShooting = true;

        switch (Data.FireType)
        {
            case Game.Enums.FireType.Single:
                while (_timer <= 0.0)
                {
                    QueueShot();
                    _timer += Data.FireDelay;
                }
                break;
            case Game.Enums.FireType.Burst:
                int shotCount = Mathf.Min(Data.BurstCount, Data.Ammo);
                for (int i = 0; i < shotCount; i++)
                {
                    QueueShot((ulong)(Data.BurstInterval * 1000.0 * i));
                }
                _timer += Data.FireDelay + ((shotCount - 1) * Data.BurstInterval);
                break;
            case Game.Enums.FireType.Shotgun:
                for (int i = 0; i < Data.ShotCount; i++)
                {
                    QueueShot();
                }
                Data.Ammo--;
                _timer += Data.FireDelay;
                break;
        }
    }

    private void Fire(HitscanEntry entry)
    {
        HitscanAutoload.Instance.FireHitscan(entry);
    }

    private void QueueShot(ulong timeOffset = 0)
    {
        (HitscanEntry entry, ulong timePoint) tuple = (new()
        {
            Damage = Data.Damage.Scaled,
            Pierce = Data.Pierce,
            OriginPoint = GlobalPosition,
            MaxDistance = Data.BulletRange,
            Direction = GetRandomDirection()
        },
        Time.GetTicksMsec() + timeOffset
        );

        _shotQueue.Enqueue(tuple);
    }

    // public void StartShooting()
    // {
    //     _shooting = true;
    // }
    // public void StopShooting()
    // {
    //     _shooting = false;
    //     _shotQueue.Clear();
    // }

    public async void Reload()
    {
        if (_reloading) return;

        // check if player has ammo to reload
        Player player = GameManager.Instance.Player;
        int playerAmmoAmount = player.Inventory.GetAmmo(Data.AmmoType, Data.AmmoWeight);
        if (playerAmmoAmount == 0)
        {
            return;
        }

        _reloading = true;

        // i hate my project architecture
        Data.TemporaryMethodInvokeStartedReloadingEvent();


        // _reloading = false; // how did i write this?
        await Task.Delay((int)(Data.ReloadTime * 1000.0));
        int ammoNeeded = Data.MaxAmmo - Data.Ammo;

        int ammoAdded = Mathf.Min(playerAmmoAmount, ammoNeeded);

        Data.Ammo += ammoAdded;

        player.Inventory.RemoveAmmo(ammoAdded, Data.AmmoType, Data.AmmoWeight);

        _reloading = false;
    }

    private bool CanShoot()
    {
        return _timer <= 0.0f && Data.Ammo > 0 && _reloading == false && !_isShooting;
    }

    private Vector3 GetRandomDirection()
    {
        // get random angle using SpreadAngle from GunData
        float spread = (float)GD.RandRange(-Data.SpreadAngle / 2.0f, Data.SpreadAngle / 2.0f);

        // return the random direction using the random spread based on current gun position and rotation
        return -GlobalBasis.Z.Rotated(Vector3.Up, (float)Mathf.DegToRad(spread));
        // return -GlobalBasis.Z.Rotated(Vector3.Up, Mathf.Pi * 0.9f);
    }
}
