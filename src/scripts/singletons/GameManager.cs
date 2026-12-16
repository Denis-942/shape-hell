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

    private string _lastPlayedVersion;
    private GunData _starterWeaponData;
    private GunData _starterEditorWeaponData;
    private int _waveEnemiesLeft;
    private PackedScene _ammoDropScene;


    // ! Methods

    public override void _EnterTree()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
    }

    public override void _Ready()
    {
        LoadWeaponDatas();

        EnemyDied += OnEnemyDied;
        Player.Died += OnPlayerDied;
        WaveFinished += OnWaveFinished;
        EnemyKillCount = 0;
        PlayerDeathCount = 0;
        HighScore = 0;
        BestWave = 0;
        Playtime = 0;
        _ammoDropScene = GD.Load<PackedScene>("res://src/scenes/drops/ammo_drop.tscn");

        _lastPlayedVersion = Utils.Functions.ProjectInfo.GetVersion();

        LoadGameData();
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
        GD.Print("count ", Player.Inventory.Count);

        // TODO: move to Player OnGameStarted event method
        // Reset player position, clear inventory, heal, and give ammo
        Player.GlobalPosition = new Vector3(0.0f, 2.0f, 0.0f);
        Player.Inventory.Clear();
        Player.Health.Value = Player.MaxHealth.Scaled;
        Player.Inventory.SetAmmo(400, AmmoType.Bullet, AmmoWeight.Light);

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

        GD.Print("count ", Player.Inventory.Count);


        // NOTE temporary
        {
            AmmoType type = AmmoType.Bullet;
            AmmoWeight weight = AmmoWeight.Light;
            int amount = 10;

            Spawner.Spawn<AmmoDrop>(_ammoDropScene, (ammoDrop) =>
            {
                ammoDrop.Amount = amount;
                ammoDrop.Type = type;
                ammoDrop.Weight = weight;
                ammoDrop.Position = new Vector3(0.0f, 3.0f, -10.0f);
                ItemHolder.AddChild(ammoDrop);
            });
        }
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

    private void StartWave(int waveNumber)
    {
        CurrentWave = waveNumber;

        // NOTE temporary commented
        // int waveEnemyCount = 0;

        int waveEnemyAmount = (int)(5 + (CurrentWave * 0.95f));

        // TODO: implement spawning

        Player.Level.Value = CurrentWave;
        WaveStarted?.Invoke(CurrentWave);
        SaveGameData();
    }

    private void StartNextWave()
    {
        StartWave(CurrentWave + 1);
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

        Spawner.Spawn<WeaponDrop>(weaponScene, (weaponDrop) =>
        {
            weaponDrop.Data = _starterWeaponData;
            weaponDrop.Data.Level.Value = 1;
            weaponDrop.Position = weaponPosition;
            ItemHolder.AddChild(weaponDrop);
        });
    }

    private void OnEnemyDied(Enemy enemy)
    {
        _waveEnemiesLeft--;
        EnemyKillCount++;
        Score += (int)(10 + ((CurrentWave - 1) * 0.5f));

        // TODO: move to Enemy
        // Weapon spawning
        bool hasWeaponDrop = GD.Randf() <= 0.20f - Mathf.Min((CurrentWave - 1) * 0.005f, 0.15f);
        if (hasWeaponDrop)
        {
            Dice<Rarity> raritySet = new();
            raritySet.AddEntries(
                (Rarity.Common, 0.25f),
                (Rarity.Uncommon, 0.28f),
                (Rarity.Rare, 0.20f),
                (Rarity.Epic, 0.12f),
                (Rarity.Legendary, 0.05f)
            );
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
            GunData itemData = Utils.Functions.RandomElement(items);
            itemData.Level.Value = enemy.Level.Value;
            Spawner.Spawn<WeaponDrop>(itemData.DropScene, (weaponDrop) =>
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
            float typeMultiplier = type == AmmoType.Bullet ? 4.0f : 1.0f;
            float weightMultiplier = 5.0f - ((int)weight * 2);
            int amount = (int)(Random.Shared.Next(1, 11) * levelMultiplier * typeMultiplier * weightMultiplier);

            Spawner.Spawn<AmmoDrop>(_ammoDropScene, (ammoDrop) =>
            {
                ammoDrop.Amount = amount;
                ammoDrop.Type = type;
                ammoDrop.Weight = weight;
                ammoDrop.Position = enemy.Position;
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
        await Task.Delay(1000);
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
            GD.PushWarning("failed to load game data");
        }

        HighScore = (int)config.GetValue("stats", "high_score", 0);
        BestWave = (int)config.GetValue("stats", "best_wave", 0);
        Playtime = (double)config.GetValue("stats", "playtime", 0.0);
        _lastPlayedVersion = (string)config.GetValue("general", "last_played_version", "");
    }
}
