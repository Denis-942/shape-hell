using Godot;
using Game.Interfaces;
using Utils.Types;
using System;

namespace Game;

[GlobalClass]
public partial class Spawner : Node, IHasLevel
{
    private static PackedScene _coinDropScene; // TODO: move to GameManager
    private static PackedScene _ammoDropScene; // TODO: move to GameManager

    public Level Level { get; private set; }

    private Node _spawnParent;
    private bool _isActive = false;
    private float _spawnTimer;
    private int _totalSpawnCount;
    private int _spawnCount;
    private SpawnerData _data;

    public Spawner(SpawnerData data)
    {
        _data = data;
        _spawnTimer = _data.SpawnInterval;
        GameManager.Instance.SpawnerHolder.AddChild(this);
    }

    public override void _Process(double delta)
    {
        if (!_data.SpawnInfinitely && _spawnCount >= _data.TotalSpawnAmount)
        {
            QueueFree();
        }

        if (!_isActive || _totalSpawnCount >= _data.SpawnLimit)
        {
            return;
        }
        _spawnTimer -= (float)delta;

        // TODO: test "count"
        int count = Mathf.Min(_data.SpawnAmount - _spawnCount, _data.TotalSpawnAmount - _totalSpawnCount);
        for (int i = 0; i < count; i++)
        {
            Spawn();
            _totalSpawnCount++;
        }
    }

    public void Spawn()
    {
        Node3D scene = _data.SpawnScene.Instantiate<Node3D>();
        scene.TreeExiting += () => _spawnCount--;

        scene.Position = GetRandomPosition();
        _spawnParent.AddChild(scene);

        _spawnCount++;

        _spawnTimer = _data.SpawnInterval;
    }

    public static void Spawn<T>(PackedScene spawnScene, Action<T> initFunc = null) where T : class
    {
        T scene = spawnScene.Instantiate<T>();
        initFunc?.Invoke(scene);
    }

    public void Activate(bool resetTimer)
    {
        _isActive = true;
        if (resetTimer) _spawnTimer = _data.SpawnInterval;
    }

    public void Deactivate()
    {
        _isActive = false;
    }

    public bool IsActive()
    {
        return _isActive;
    }

    private Vector3 GetRandomPosition()
    {
        // get random values from 1.0 inclusive to 1.0 exclusive
        float directionX = Random.Shared.NextSingle() * 2 - 1.0f;
        float directionZ = Random.Shared.NextSingle() * 2 - 1.0f;

        Vector3 direction = new Vector3(directionX, 0.0f, directionZ).Normalized();

        // get random offset using the radius from _data
        Vector3 offset = direction * (Random.Shared.NextSingle() * (_data.SpawnRadius / 2.0f));

        return _data.SpawnPosition + offset;
    }
}
