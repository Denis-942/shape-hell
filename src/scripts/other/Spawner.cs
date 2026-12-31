using Godot;
using Game.Interfaces;
using Utils.Types;
using System;

namespace Game;

// [GlobalClass]
public partial class Spawner<T> where T : Node3D // : Node
{
    public event Action Finished;
    public event Action<Node> Spawned;
    public event Action SpawnedWave;
    private event Action<int> SpawnCountChanged;

    private int SpawnCount
    {
        get => _spawnCount;
        set
        {
            _spawnCount = value;
            SpawnCountChanged?.Invoke(_spawnCount);
        }
    }
    private int _spawnCount;

    private int _totalSpawnCount;
    private SpawnerData _data;
    private Timer _timer;
    private Action<T> _initFunc;


    public Spawner(SpawnerData data, Action<T> initFunc)
    {
        _data = data;
        _initFunc = initFunc;
        _timer = new()
        {
            Name = "SpawnerTimer",
        };
        _timer.Timeout += () =>
        {
            int count = Mathf.Min(Mathf.Min(_data.SpawnLimit - SpawnCount, _data.SpawnAmount), _data.TotalSpawnAmount - _totalSpawnCount);
            for (int i = 0; i < count; i++)
            {
                Spawn();
            }
            SpawnedWave?.Invoke();
        };
        SpawnCountChanged += (count) =>
        {
            if (count >= _data.SpawnLimit)
            {
                _timer.Stop();
            }
            else if (_totalSpawnCount >= _data.TotalSpawnAmount)
            {
                _timer.Stop();
                Finished?.Invoke();
            }
            else
            {
                if (_timer.IsStopped())
                {
                    _timer.Start(_data.SpawnInterval);
                }
            }
        };
        SpawnedWave += () =>
        {
            if (SpawnCount < _data.SpawnLimit && _totalSpawnCount < _data.TotalSpawnAmount)
            {
                _timer.Start(_data.SpawnInterval);
            }
        };
        GameManager.Instance.TimerHolder.AddChild(_timer);
        _timer.Start();
    }

    public void Spawn()
    {
        T node;

        if (_data.SpawnSceneArr != null && _data.SpawnSceneArr.Length > 0)
        {
            node = Utils.Functions.RandomElement(_data.SpawnSceneArr).Instantiate<T>();
        }
        else
        {
            node = _data.SpawnScene.Instantiate<T>();
        }

        node.TreeExiting += () => SpawnCount--;

        node.Position = GetRandomPosition();

        _initFunc.Invoke(node);

        _data.SpawnParent.AddChild(node);


        _totalSpawnCount++;
        SpawnCount++;

        Spawned?.Invoke(node);
    }

    public static void Spawn(PackedScene spawnScene, Action<T> initFunc = null)
    {
        T scene = spawnScene.Instantiate<T>();
        initFunc?.Invoke(scene);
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
