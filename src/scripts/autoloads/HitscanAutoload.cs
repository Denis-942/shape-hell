using Godot;
using System.Collections.Generic;

namespace Game;

public struct HitscanEntry
{
    public required float Damage;
    public required int Pierce;
    public required Vector3 OriginPoint;
    public required Vector3 Direction;
    public required float MaxDistance;
}

public partial class HitscanAutoload : Node
{
    public static HitscanAutoload Instance { get; private set; }

    private PackedScene _hitscanScene;

    private const int PoolSize = 1024 * 8;
    private Sprite3D[] _hitscanSpriteArr = new Sprite3D[PoolSize];
    private List<bool> _availableHitscanFlagList = new(PoolSize);
    private Queue<HitscanEntry> _hitscanEntryQueue = new(PoolSize);
    private int[] _hitscanDisposalArr = new int[PoolSize];
    private int _currentIndex = 0;
    private Node3D _node;
    private PhysicsIntersectRayResult3D _rayResult = new();

    public override async void _EnterTree()
    {
        Instance = this;
        _hitscanScene = ResourceLoader.Load<PackedScene>("res://src/scenes/hitscan_sprite.tscn");
        _node = new Node3D();
        GetTree().Root.CallDeferred(MethodName.AddChild, _node);

        for (int i = 0; i < PoolSize; i++)
        {
            _hitscanDisposalArr[i] = -1;
            _availableHitscanFlagList.Add(true);
        }

        await Utils.Functions.DelayFrame();

        for (int i = 0; i < PoolSize; i++)
        {
            _hitscanSpriteArr[i] = CreateHitscan();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        HandleQueuedHitscanEntries();
        HandleHitscanDisposal();
    }

    public void FireHitscan(HitscanEntry entry)
    {
        _hitscanEntryQueue.Enqueue(entry);
    }

    private void HandleHitscanDisposal()
    {
        for (int i = 0; i < PoolSize; i++)
        {
            if (_hitscanDisposalArr[i] == 0)
            {
                _availableHitscanFlagList[i] = true;
                _hitscanSpriteArr[i].Visible = false;
            }
            _hitscanDisposalArr[i]--;
        }
    }

    private void HandleQueuedHitscanEntries()
    {
        while (_hitscanEntryQueue.Count > 0)
        {
            HitscanEntry entry = _hitscanEntryQueue.Dequeue();

            HandleHitscanEntry(entry);
        }
    }

    private void HandleHitscanEntry(HitscanEntry entry)
    {
        int index = GetAvailableHitscanIndex();
        ushort frameCount = 6;//(ushort)(entry.MaxDistance / 5);
        _hitscanDisposalArr[index] = frameCount;
        _availableHitscanFlagList[index] = false;

        PhysicsDirectSpaceState3D spaceState = _node.GetWorld3D().DirectSpaceState;
        Vector3 originPoint = entry.OriginPoint;
        Vector3 endPoint = entry.OriginPoint + entry.Direction * entry.MaxDistance;

        Sprite3D sprite = _hitscanSpriteArr[index];
        Vector3 spriteScale = sprite.Scale with { X = entry.MaxDistance, Y = 0.1f };
        Vector3 spriteEndPoint = endPoint;

        // 4 = enemy layer
        uint layer = 4;

        Godot.Collections.Array<Rid> excluded = [];

        int pierceUsed = 0;

        for (int i = 0; i < entry.Pierce; i++)
        {
            var parameters = PhysicsRayQueryParameters3D.Create(originPoint, endPoint, layer, excluded);

            if (spaceState.IntersectRayInto(parameters, _rayResult))
            {
                pierceUsed++;

                // TODO: damage enemy and add it to excluded
                // TODO: test this later
                if (_rayResult.Collider is Enemy enemy)
                {
                    enemy.TakeDamage(entry.Damage);
                    // excluded.Add(_rayResult.ColliderRid);
                }
                else
                {
                }
                excluded.Add(_rayResult.ColliderRid);

                if (pierceUsed == entry.Pierce)
                {
                    spriteScale = spriteScale with { X = entry.OriginPoint.DistanceTo(_rayResult.Position) };
                    spriteEndPoint = _rayResult.Position;
                }

                originPoint = _rayResult.Position;
            }
            else
            {
                break;
            }
        }

        sprite.LookAtFromPosition((entry.OriginPoint + spriteEndPoint) / 2, spriteEndPoint);
        Vector3 rot = sprite.Rotation;
        sprite.Rotation = rot with { X = rot.X - Mathf.Pi / 2, Z = rot.Z + Mathf.Pi / 2 };

        sprite.Scale = spriteScale;

        sprite.Visible = true;
    }


    private Sprite3D CreateHitscan()
    {
        Sprite3D hitscan = _hitscanScene.Instantiate<Sprite3D>();
        GameManager.Instance.BulletHolder.AddChild(hitscan);
        hitscan.Visible = false;
        hitscan.ProcessMode = Node.ProcessModeEnum.Disabled;
        return hitscan;
    }

    private int GetAvailableHitscanIndex()
    {
        while (_availableHitscanFlagList[_currentIndex] == false)
        {
            _currentIndex = (_currentIndex + 1) % PoolSize;
        }
        return _currentIndex;
    }
}
