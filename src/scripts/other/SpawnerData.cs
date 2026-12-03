using Godot;

namespace Game;

[GlobalClass]
public partial class SpawnerData : Resource
{
    [Export]
    public bool SpawnInfinitely = false;
    [Export]
    public int ActivationWave;
    [Export]
    public PackedScene SpawnScene;
    [Export]
    public int TotalSpawnAmount;
    [Export]
    public int SpawnAmount;
    [Export]
    public int SpawnLimit;
    [Export]
    public float SpawnInterval;
    [Export]
    public float SpawnRadius;
    [Export]
    public Vector3 SpawnPosition;
}
