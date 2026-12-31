using Godot;

namespace Game;

// TODO: maybe replace SpawnerData with required fields in Spawner ?

[GlobalClass]
public partial class SpawnerData : Resource
{
    public SpawnerData(PackedScene spawnScene)
    {
        SpawnScene = spawnScene;
    }
    public SpawnerData(PackedScene[] spawnSceneArr)
    {
        SpawnSceneArr = spawnSceneArr;
    }

    [Export]
    public required bool SpawnInfinitely = false;
    [Export]
    public required int ActivationWave;
    [Export]
    public PackedScene SpawnScene;
    [Export]
    public PackedScene[] SpawnSceneArr;
    [Export]
    public required int TotalSpawnAmount;
    [Export]
    public required int SpawnAmount;
    [Export]
    public required int SpawnLimit;
    [Export]
    public required float SpawnInterval;
    [Export]
    public required float SpawnRadius;
    [Export]
    public required Vector3 SpawnPosition;
    public required Node SpawnParent;
}
