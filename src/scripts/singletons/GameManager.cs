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

    // events

    public event Action GameStarted;
    public event Action GameStopped;
    public event Action GamePaused;
    public event Action GameUnpaused;
    public event Action<int> CurrentWaveChanged;
    public event Action<int> WaveStarted;
    public event Action<int> WaveFinished;
    public event Action<Enemy> EnemyDied;
    public event Action PlayerDied;
    public event Action<int> EnemyKillCountChanged;
    public event Action<int> PlayerDeathCountChanged;
    public event Action<int> ScoreChanged;
    public event Action<int> HighScoreChanged;
    public event Action<int> BestWaveChanged;
    public event Action<double> PlaytimeChanged;
    public event Action InventoryOpened; // TODO: move to Player
    public event Action InventoryClosed; // TODO: move to Player

    // exports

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

    // members

    public List<GunData> Items { get; private set; }

    private bool _isGamePlaying;
    public bool IsGamePlaying
    {
        get => _isGamePlaying;
        private set
        {
            _isGamePlaying = value;
            GetTree().Paused = !_isGamePlaying || _isGamePaused;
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
            if (_isGamePaused)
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


    // methods

    public override void _EnterTree()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
    }

    public override void _Ready()
    {
        LoadWeaponDatas();

        EnemyDied += OnEnemyDied;
        PlayerDied += OnPlayerDied;
        WaveFinished += OnWaveFinished;
        EnemyKillCount = 0;
        PlayerDeathCount = 0;
        HighScore = 0;
        BestWave = 0;
        Playtime = 0;

        _lastPlayedVersion = Utils.Functions.ProjectInfo.GetVersion();

        // TODO: load player data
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
    }

    public void QuitGame()
    {
        GetTree().Quit();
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
            Items.Add(GD.Load<GunData>(path + file));
        }

        // TODO: set correct paths
        _starterWeaponData = GD.Load<GunData>("res://src/resources/");
        _starterEditorWeaponData = GD.Load<GunData>("res://src/resources/");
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
            weaponScene = _starterEditorWeaponData.GunScene;
        }
        else
        {
            weaponScene = _starterWeaponData.GunScene;
        }

        Spawner.Spawn<Gun>(weaponScene, (gun) =>
        {
            gun.Position = weaponPosition;
            gun.Data.Level.Value = 1;
            ItemHolder.AddChild(gun);
        });
    }

    private void OnEnemyDied(Enemy enemy)
    {
        // TODO: implement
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
        // TODO: implement
    }

    private void LoadGameData()
    {
        // TODO: implement
    }
}
