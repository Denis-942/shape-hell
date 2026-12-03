using Godot;
using System;
using System.Threading.Tasks;
using Utils.Types;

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


    // methods

    public override void _EnterTree()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
    }

    public override void _Ready()
    {
        // TODO: load weapon datas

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
        // TODO: implement
    }

    public void QuitGame()
    {
        GetTree().Quit();
    }

    private void StartWave(int waveNumber)
    {
        // TODO: implement
    }

    private void StartNextWave()
    {
        StartWave(CurrentWave + 1);
    }

    private void KillAllEnemies()
    {
        // TODO: implement
    }

    private void ClearAllDrops()
    {
        // TODO: implement
    }

    private void LoadWeaponDatas()
    {
        // TODO: implement
    }

    private void SpawnStarterWeapon()
    {
        // TODO: implement
    }

    private void OnEnemyDied(Enemy enemy)
    {
        // TODO: implement
    }

    private void OnPlayerDied()
    {
        // TODO: implement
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
