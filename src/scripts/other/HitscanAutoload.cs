using Godot;
using System.Collections.Generic;

namespace Game;

public struct HitscanEntry
{
    public float Damage;
    public int Pierce;
    public Vector3 OriginPoint;
    public Vector3 Direction;
    public float MaxDistance;
}

public partial class HitscanAutoload : Node // Autoload
{
    public static HitscanAutoload Instance { get; private set; }

    private PackedScene _hitscanScene;

    private const int MAX_HITSCANS = 128;
    private Sprite3D[] _hitscanSpriteArr = new Sprite3D[MAX_HITSCANS];
    private List<bool> _availableHitscanFlagList = new(MAX_HITSCANS);
    private HitscanEntry[] _hitscanEntryArr = new HitscanEntry[MAX_HITSCANS];
    // private List<bool> l = new(128);
    private int _currentIndex = 0;

    public override void _EnterTree()
    {
        // TODO: set a correct path
        _hitscanScene = ResourceLoader.Load<PackedScene>("res://src/scenes/");

        for (int i = 0; i < MAX_HITSCANS; i++)
        {
            _hitscanSpriteArr[i] = CreateHitscan();
        }
    }

    public void FireHitscan(HitscanEntry hitscan)
    {
        int index = GetAvailableHitscanIndex();

    }


    private Sprite3D CreateHitscan()
    {
        Sprite3D hitscan = _hitscanScene.Instantiate<Sprite3D>();
        // TODO: add the hitscan as a child (to a holder or smth)
        GameManager.Instance.BulletHolder.AddChild(hitscan);
        hitscan.Visible = false;
        hitscan.ProcessMode = Node.ProcessModeEnum.Disabled;
        return hitscan;
    }

    private int GetAvailableHitscanIndex()
    {
        while (_availableHitscanFlagList[_currentIndex] == false)
        {
            _currentIndex++;

        }
        int index = _availableHitscanFlagList.IndexOf(true);
        return index == -1 ? 0 : index;
    }
}
