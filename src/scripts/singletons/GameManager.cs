using Godot;
using System;
using System.Threading.Tasks;
using Utils.Types;
using Game.Enums;
using System.Collections.Generic;
using Game.Types;

namespace Game;

// NOTE idea: move exported nodes to a GameNodes class and make GameManager a static class

[GlobalClass]
public sealed partial class GameManager : Node
{
    // singleton instance
    private static GameManager _instance;
    public static GameManager Instance
    {
        get => _instance;
        private set
        {
            if (_instance != null || _instance == value)
            {
                return;
            }
            else
            {
                _instance = value;
            }
        }
    }

    // ! Constants

    const string GameDataPath = "user://data.cfg";
    const string GameDataPassword = "";

    // ! Events

    public event Action GameStarted;
    public event Action GameExited;
    public event Action GamePaused;
    public event Action GameUnpaused;
    public event Action<int> CurrentWaveChanged;
    public event Action<int> WaveStarted;
    public event Action<int> WaveFinished;
    public event Action<Enemy> EnemyDied;
    public event Action<int> EnemyKillCountChanged;
    public event Action<int> PlayerDeathCountChanged;
    public event Action<int> ScoreChanged;
    public event Action<int> HighScoreChanged;
    public event Action<int> BestWaveChanged;
    public event Action<double> PlaytimeChanged;
    public event Action<int> EnemyCountChanged;
    public event Action InventoryOpened; // TODO: move to Player
    public event Action InventoryClosed; // TODO: move to Player

    // ! Exports

    [Export]
    public Player Player { get; private set; }
    [Export]
    public Node EntityHolder { get; private set; }
    [Export]
    public Node ItemHolder { get; private set; }
    [Export]
    public Node SpawnerHolder { get; private set; }
    [Export]
    public Node BulletHolder { get; private set; }
    [Export]
    public Node TimerHolder { get; private set; }
    [Export]
    public Node3D Map { get; private set; }
    [Export]
    public Camera3D MainMenuCamera { get; private set; }
    [Export]
    public CanvasLayer CanvasRoot { get; private set; }
    [Export]
    public Marker3D SpawnerPosition { get; private set; } // NOTE temporary
    [Export]
    public ItemTooltip ItemTooltip { get; private set; }

    // ! Members

    public List<GunData> Items { get; private set; }

    private bool _isGamePlaying;
    public bool IsGamePlaying
    {
        get => _isGamePlaying;
        private set
        {
            _isGamePlaying = value;
            GetTree().Paused = !_isGamePlaying || _isGamePaused;
            if (GetTree().Paused)
            {
                GamePaused?.Invoke();
            }
            else
            {
                GameUnpaused?.Invoke();
            }
        }
    }

    private bool _isGamePaused;
    public bool IsGamePaused
    {
        get => _isGamePaused;
        private set
        {
            _isGamePaused = value;
            GetTree().Paused = !_isGamePlaying || _isGamePaused;
            if (GetTree().Paused)
            {
                GamePaused?.Invoke();
            }
            else
            {
                GameUnpaused?.Invoke();
            }
        }
    }

    private int _enemyKillCount;
    public int EnemyKillCount
    {
        get => _enemyKillCount;
        private set
        {
            _enemyKillCount = value;
            EnemyKillCountChanged?.Invoke(_enemyKillCount);
        }
    }

    private int _playerDeathCount;
    public int PlayerDeathCount
    {
        get => _playerDeathCount;
        private set
        {
            _playerDeathCount = value;
            PlayerDeathCountChanged?.Invoke(_playerDeathCount);
        }
    }

    private int _score;
    public int Score
    {
        get => _score;
        private set
        {
            _score = value;
            ScoreChanged?.Invoke(_score);
            if (_score > HighScore)
            {
                HighScore = _score;
            }
        }
    }

    private int _highScore;
    public int HighScore
    {
        get => _highScore;
        private set
        {
            _highScore = value;
            HighScoreChanged?.Invoke(_highScore);
        }
    }

    private int _currentWave;
    public int CurrentWave
    {
        get => _currentWave;
        private set
        {
            _currentWave = value;
            CurrentWaveChanged?.Invoke(_currentWave);
            if (_currentWave > BestWave)
            {
                BestWave = _currentWave;
            }
        }
    }

    private int _bestWave;
    public int BestWave
    {
        get => _bestWave;
        private set
        {
            _bestWave = value;
            BestWaveChanged?.Invoke(_bestWave);
        }
    }

    private double _playtime;
    public double Playtime
    {
        get => _playtime;
        private set
        {
            _playtime = value;
            PlaytimeChanged?.Invoke(_playtime);
        }
    }

    private int _enemyCount;
    public int EnemyCount
    {
        get => _enemyCount;
        private set
        {
            _enemyCount = value;
            EnemyCountChanged?.Invoke(_enemyCount);
        }
    }

    private string _lastPlayedVersion;
    private GunData _starterWeaponData;
    private GunData _starterEditorWeaponData;
    private PackedScene _ammoDropScene;
    private PackedScene _cubeEnemyScene;
    private PackedScene _cuboidEnemyScene;
    private PackedScene _cylinderEnemyScene;
    private List<Spawner<Enemy>> _spawners = [];


    // ! Methods

    public override void _EnterTree()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
    }

    public async override void _Ready()
    {
        LoadWeaponDatas();

        EnemyDied += OnEnemyDied;
        Player.Died += OnPlayerDied;
        WaveFinished += OnWaveFinished;
        EnemyCountChanged += OnEnemyCountChanged;
        EnemyKillCount = 0;
        PlayerDeathCount = 0;

        HighScore = 0;
        BestWave = 0;
        Playtime = 0;

        _ammoDropScene = GD.Load<PackedScene>("res://src/scenes/drops/ammo_drop.tscn");

        _cubeEnemyScene = GD.Load<PackedScene>("res://src/scenes/enemies/cube_enemy.tscn");
        _cuboidEnemyScene = GD.Load<PackedScene>("res://src/scenes/enemies/cuboid_enemy.tscn");
        _cylinderEnemyScene = GD.Load<PackedScene>("res://src/scenes/enemies/cylinder_enemy.tscn");

        _lastPlayedVersion = Utils.Functions.ProjectInfo.GetVersion();


        await Utils.Functions.DelayFrame();

        LoadGameData();

        // go to main menu
        ExitGame();
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("toggle_pause"))
        {
            if (_isGamePlaying)
            {
                IsGamePaused = !IsGamePaused;
            }
        }

        if (Input.IsActionJustPressed("toggle_inventory"))
        {
            if (_isGamePlaying)
            {
                if (!_isGamePaused)
                {
                    IsGamePaused = true;
                    InventoryOpened?.Invoke();
                }
                else
                {
                    IsGamePaused = false;
                    InventoryClosed?.Invoke();
                }
            }
        }

        Playtime += delta;
    }

    public override void _ExitTree()
    {
        SaveGameData();
    }

    public void StartGame()
    {

        // TODO: move to Player OnGameStarted event method
        // Reset player position, clear inventory, heal, and give ammo
        Player.GlobalPosition = new Vector3(0.0f, 2.0f, 0.0f);
        Player.Inventory.Clear();
        Player.Health.Value = Player.MaxHealth.Scaled;
        // Player.Inventory.SetAmmo(400, AmmoType.Bullet, AmmoWeight.Light);

        KillAllEnemies();
        ClearAllDrops();
        SpawnStarterWeapon();

        // Set default state
        Score = 0;
        EnemyKillCount = 0;
        IsGamePlaying = true;
        IsGamePaused = false;

        StartWave(1);

        GameStarted?.Invoke();



        // NOTE temporary
        {
            AmmoType type = AmmoType.Bullet;
            AmmoWeight weight = AmmoWeight.Light;
            int amount = 500;

            Spawner<AmmoDrop>.Spawn(_ammoDropScene, (ammoDrop) =>
            {
                ammoDrop.Amount = amount;
                ammoDrop.Type = type;
                ammoDrop.Weight = weight;
                ammoDrop.Position = new Vector3(0.0f, 3.0f, -10.0f);
                ItemHolder.AddChild(ammoDrop);
            });
        }
    }

    private void StartWave(int waveNumber)
    {
        CurrentWave = waveNumber;

        // NOTE temporary commented
        // int waveEnemyCount = 0;

        int waveEnemyCount = (int)(5 + (CurrentWave * 0.95f));

        PackedScene[] enemyScenes;

        if (CurrentWave >= 25)
        {
            enemyScenes = [_cubeEnemyScene, _cuboidEnemyScene, _cylinderEnemyScene];
        }
        else if (CurrentWave >= 10)
        {
            enemyScenes = [_cubeEnemyScene, _cuboidEnemyScene];
        }
        else
        {
            enemyScenes = [_cubeEnemyScene];
        }

        SpawnerData data = new(enemyScenes)
        {
            SpawnInfinitely = false,
            ActivationWave = CurrentWave,
            TotalSpawnAmount = waveEnemyCount,
            SpawnAmount = 2,
            SpawnLimit = waveEnemyCount / 2,
            SpawnInterval = 1.0f,
            SpawnRadius = 20.0f,
            SpawnPosition = SpawnerPosition.GlobalPosition,
            SpawnParent = EntityHolder
        };

        Spawner<Enemy> spawner = new(data, (enemy) =>
        {
            enemy.Level.Value = CurrentWave;
        });

        _spawners.Add(spawner);

        // wtf | is this, why does it work, and why does it need to be here
        // i just typed 'wtf' and | it worked, i have no idea why, but it works, and it needs to be here, otherwise the spawner won't spawn enemies, and i have no idea why
        // left sides are what i typed and right sides | are what godot autocompleted it to, and it works, and it needs to be here, otherwise the spawner won't spawn enemies, and i have no idea why
        // right sides are ai generated by github copilot, im crine
        //
        // anyway tf is this lambda omg
        spawner.Spawned += (enemy) =>
        {
            EnemyCount++;
            (enemy as Enemy).Died += () => { OnEnemyDied((Enemy)enemy); };
        };

        spawner.Finished += () =>
        {
            _spawners.Remove(spawner);
        };

        Player.Level.Value = CurrentWave;
        WaveStarted?.Invoke(CurrentWave);
        SaveGameData();
    }

    private void StartNextWave()
    {
        StartWave(CurrentWave + 1);
    }

    public void ExitGame()
    {
        IsGamePlaying = false;
        IsGamePaused = false;
        GameExited?.Invoke();
    }

    public void QuitGame()
    {
        GetTree().Quit();
    }

    public void PauseGame()
    {
        IsGamePaused = true;
    }

    public void UnpauseGame()
    {
        IsGamePaused = false;
    }


    private void KillAllEnemies()
    {
        foreach (Node node in EntityHolder.GetChildren())
        {
            if (node is Enemy)
            {
                node.QueueFree();
            }
        }
    }

    private void ClearAllDrops()
    {
        foreach (Node node in ItemHolder.GetChildren())
        {
            node.QueueFree();
        }
    }

    private void LoadWeaponDatas()
    {
        string path = "res://src/resources/";
        string[] files = ResourceLoader.ListDirectory(path);

        Items = new(files.Length);

        foreach (string file in files)
        {
            if (file.EndsWith('/')) continue;
            Items.Add(GD.Load<GunData>(path + file));
        }

        _starterWeaponData = GD.Load<GunData>("res://src/resources/pistol.tres");
        _starterEditorWeaponData = GD.Load<GunData>("res://src/resources/pistol.tres");
    }

    private void SpawnStarterWeapon()
    {
        // Create a random position for the weapon
        float x1 = -3.0f, x2 = 3.0f;
        float z1 = -7.0f, z2 = 7.0f;
        float x = (float)GD.RandRange(x1, x2);
        float y = 2.0f;
        float z = (float)GD.RandRange(z1, z2);

        Vector3 weaponPosition = new(x, y, z);

        PackedScene weaponScene;

        if (OS.HasFeature("editor"))
        {
            weaponScene = _starterEditorWeaponData.DropScene;
        }
        else
        {
            weaponScene = _starterWeaponData.DropScene;
        }

        Spawner<WeaponDrop>.Spawn(weaponScene, (weaponDrop) =>
        {
            weaponDrop.Data = _starterWeaponData;
            weaponDrop.Data.Level.Value = 1;
            weaponDrop.Position = weaponPosition;
            ItemHolder.AddChild(weaponDrop);
        });
    }

    private void OnEnemyCountChanged(int count)
    {
        if (count == 0 && _spawners.Count == 0)
        {
            WaveFinished?.Invoke(CurrentWave);
        }
    }

    private void OnEnemyDied(Enemy enemy)
    {
        EnemyCount--;
        EnemyKillCount++;
        Score += (int)(10 + ((CurrentWave - 1) * 0.5f));

        // TODO: move to Enemy
        // Weapon spawning
        bool hasWeaponDrop = GD.Randf() <= 0.20f - Mathf.Min((CurrentWave - 1) * 0.005f, 0.15f);
        if (hasWeaponDrop)
        {

            // TODO: preferably make those rarity sets cached and reuse them
            Dice<Rarity> raritySet = new();
            if (CurrentWave >= 25)
            {
                raritySet.AddEntries(
                    (Rarity.Common, 0.40f),
                    (Rarity.Uncommon, 0.30f),
                    (Rarity.Rare, 0.20f),
                    (Rarity.Epic, 0.09f),
                    (Rarity.Legendary, 0.01f)
                );
            }
            else if (CurrentWave >= 10)
            {
                raritySet.AddEntries(
                    (Rarity.Common, 0.45f),
                    (Rarity.Uncommon, 0.35f),
                    (Rarity.Rare, 0.15f),
                    (Rarity.Epic, 0.05f)
                );
            }
            else
            {
                raritySet.AddEntries(
                    (Rarity.Common, 0.50f),
                    (Rarity.Uncommon, 0.40f),
                    (Rarity.Rare, 0.10f)
                );
            }

            Rarity rarity = raritySet.Roll();
            float positionX = enemy.GlobalPosition.X + (float)GD.RandRange(-1.0, 1.0);
            float positionZ = enemy.GlobalPosition.Z + (float)GD.RandRange(-1.0, 1.0);
            Vector3 itemPosition = new(positionX, 1.0f, positionZ);
            List<GunData> items = [];
            foreach (GunData item in Items)
            {
                if (item.Rarity == rarity) items.Add(item);
            }
            int randomItemIndex = Random.Shared.Next(0, items.Count);
            GunData itemData = Utils.Functions.RandomElement(items).Copy();
            itemData.Level.Value = enemy.Level.Value;
            Spawner<WeaponDrop>.Spawn(itemData.DropScene, (weaponDrop) =>
            {
                weaponDrop.Data = itemData;
                weaponDrop.Position = itemPosition;
                ItemHolder.AddChild(weaponDrop);
            });
        }

        // TODO: move to Enemy
        // Ammo spawning
        bool hasAmmoDrop = GD.Randf() <= 0.80f - Mathf.Min((CurrentWave - 1) * 0.01f, 0.70f);
        if (hasAmmoDrop)
        {
            AmmoType type = Utils.Functions.RandomElement(Enum.GetValues<AmmoType>());
            AmmoWeight weight = Utils.Functions.RandomElement(Enum.GetValues<AmmoWeight>());
            float levelMultiplier = 1.0f + ((enemy.Level - 1) * 0.1f);
            float typeMultiplier = type == AmmoType.Bullet ? 3.0f : 1.0f;
            float weightMultiplier = 3.0f - ((int)weight);
            int amount = (int)(Random.Shared.Next(1, 11) * levelMultiplier * typeMultiplier * weightMultiplier);

            Spawner<AmmoDrop>.Spawn(_ammoDropScene, (ammoDrop) =>
            {
                ammoDrop.Amount = amount;
                ammoDrop.Type = type;
                ammoDrop.Weight = weight;
                ammoDrop.Position = enemy.Position;
                ItemHolder.AddChild(ammoDrop);
            });
        }
    }

    private void OnPlayerDied()
    {
        PlayerDeathCount++;
        IsGamePlaying = false;
    }

    private async void OnWaveFinished(int wave)
    {
        await Utils.Functions.Delay(2000);
        StartNextWave();
    }

    private void SaveGameData()
    {
        ConfigFile config = new();
        config.SetValue("stats", "high_score", HighScore);
        config.SetValue("stats", "best_wave", BestWave);
        config.SetValue("stats", "playtime", Playtime);
        config.SetValue("general", "last_played_version", _lastPlayedVersion);
        // why do i even encrypt this shit when the source code is public???
        // have a nice day btw, if youre reading this
        config.SaveEncryptedPass(GameDataPath, GameDataPassword);
    }

    private void LoadGameData()
    {
        ConfigFile config = new();
        // the data is so secure with the "" password, cybersecurity expert
        Error err = config.LoadEncryptedPass(GameDataPath, GameDataPassword);

        if (err != Error.Ok)
        {
            GD.PushError("failed to load game data");
        }

        HighScore = (int)config.GetValue("stats", "high_score", 0);
        BestWave = (int)config.GetValue("stats", "best_wave", 0);
        Playtime = (double)config.GetValue("stats", "playtime", 0.0);
        _lastPlayedVersion = (string)config.GetValue("general", "last_played_version", "");
    }
}
