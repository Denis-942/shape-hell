using Godot;
using System;
using System.Collections.Generic;
using Game.Types;
using Game.Enums;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Game;

public partial class UISystem : Node
{
    [ExportSubgroup("Main Menu", "_mainMenu")]
    [Export]
    private Control _mainMenu;
    [Export]
    private Button _mainMenuStartButton;
    [Export]
    private Button _mainMenuQuitButton;
    [Export]
    private Label _mainMenuHighScoreLabel;
    [Export]
    private Label _mainMenuBestWaveLabel;
    [Export]
    private Label _mainMenuPlaytimeLabel;
    [Export]
    private Camera3D _mainMenuCamera;

    [ExportSubgroup("Pause Menu", "_pauseMenu")]
    [Export]
    private Control _pauseMenu;
    [Export]
    private Button _pauseMenuResumeButton;
    [Export]
    private Button _pauseMenuMainMenuButton;

    [ExportSubgroup("Death Menu", "_deathMenu")]
    [Export]
    private Control _deathMenu;
    [Export]
    private Button _deathMenuRestartButton;
    [Export]
    private Button _deathMenuMainMenuButton;
    [Export]
    private Label _deathMenuEnemyKillCountLabel;

    [ExportSubgroup("Inventory Menu", "_inventoryMenu")]
    [Export]
    private Control _inventoryMenu;
    [Export]
    private Control _inventoryMenuInventorySlots;

    [ExportSubgroup("Gameplay Overlay", "_gameplayOverlay")]
    [Export]
    private Control _gameplayOverlay;
    [Export]
    private Label _gameplayOverlayScoreLabel;
    [Export]
    private Label _gameplayOverlayHighScoreLabel;
    [Export]
    private Label _gameplayOverlayCurrentWaveLabel;
    [Export]
    private Label _gameplayOverlayBestWaveLabel;
    [Export]
    private Control _gameplayOverlayHotbarSlots;

    [ExportSubgroup("Gameplay Overlay/Player", "_gameplayOverlayPlayer")]
    [Export]
    private ProgressBar _gameplayOverlayPlayerHealthProgressBar;
    [Export]
    private Label _gameplayOverlayPlayerHealthLabel;
    [Export]
    private Label _gameplayOverlayPlayerHealthPercentageLabel;
    [Export]
    private Label _gameplayOverlayPlayerAmmoLabel;
    [Export]
    private Label _gameplayOverlayPlayerBulletAmmoLabel;
    [Export]
    private Label _gameplayOverlayPlayerShellAmmoLabel;


    private PackedScene _inventorySlotScene;

    private PackedScene _hotbarSlotScene;

    private List<Control> _menus = [];

    private List<InventorySlot> _inventorySlots;

    private List<HotbarSlot> _hotbarSlots;



    public override void _EnterTree()
    {
        ProcessMode = ProcessModeEnum.Always;
    }

    public override void _Ready()
    {
        InitEvents();
        InitGameEvents();

        _menus.Add(_mainMenu);
        _menus.Add(_pauseMenu);
        _menus.Add(_deathMenu);
        _menus.Add(_inventoryMenu);

        _inventorySlotScene = GD.Load<PackedScene>("res://src/scenes/ui/inventory_slot.tscn");
        _hotbarSlotScene = GD.Load<PackedScene>("res://src/scenes/ui/hotbar_slot.tscn");

        Debug.Assert(_inventorySlotScene != null);
        Debug.Assert(_hotbarSlotScene != null);

        InitSlots();

        HideOverlay(_gameplayOverlay);
        ShowMenu(_mainMenu);
    }

    private void InitEvents()
    {
        _mainMenuStartButton.Pressed += GameManager.Instance.StartGame;
        _mainMenuQuitButton.Pressed += GameManager.Instance.QuitGame;

        _pauseMenuResumeButton.Pressed += GameManager.Instance.UnpauseGame;
        _pauseMenuMainMenuButton.Pressed += GameManager.Instance.ExitGame;

        _deathMenuRestartButton.Pressed += GameManager.Instance.StartGame;
        _deathMenuMainMenuButton.Pressed += GameManager.Instance.ExitGame;

        _gameplayOverlayPlayerAmmoLabel.Text = "0 / 0";
        _gameplayOverlayPlayerBulletAmmoLabel.Text = "Bullets  0 L / 0 M / 0 H";
        _gameplayOverlayPlayerShellAmmoLabel.Text = "Shells   0 L / 0 M / 0 H";
    }

    private void InitGameEvents()
    {
        GameManager game = GameManager.Instance;

        game.GameStarted += OnGameStarted;
        game.GameExited += OnGameExited;
        game.GamePaused += OnGamePaused;
        game.GameUnpaused += OnGameUnpaused;
        game.WaveStarted += OnWaveStarted;

        game.ScoreChanged += OnScoreChanged;
        game.HighScoreChanged += OnHighScoreChanged;
        game.BestWaveChanged += OnBestWaveChanged;
        game.PlaytimeChanged += OnPlaytimeChanged;
        game.EnemyKillCountChanged += OnEnemyKillCountChanged;

        game.Player.Health.ChangedCompared += OnPlayerHealthChanged;
        game.Player.Died += OnPlayerDied;

        game.InventoryOpened += OnInventoryOpened;
        game.InventoryClosed += OnInventoryClosed;
        game.Player.Inventory.AmmoAmountChanged += OnInventoryAmmoAmountChanged;
        game.Player.Inventory.SlotUpdated += OnInventorySlotUpdated;

        game.Player.Hotbar.WeaponEquipped += OnHotbarWeaponEquipped;
        game.Player.Hotbar.WeaponUnequipped += OnHotbarWeaponUnequipped;
    }

    private void HideAllMenus()
    {
        foreach (Control menu in _menus)
        {
            HideMenu(menu);
        }
    }

    private void ShowMenu(Control menu)
    {
        HideAllMenus();
        menu.Show();
    }

    private void HideMenu(Control menu)
    {
        menu.Hide();
    }

    private void ToggleMenu(Control menu)
    {
        if (menu.Visible)
        {
            HideMenu(menu);
        }
        else
        {
            ShowMenu(menu);
        }
    }

    private void ShowOverlay(Control overlay)
    {
        overlay.Show();
    }

    private void HideOverlay(Control overlay)
    {
        overlay.Hide();
    }

    private void InitSlots()
    {
        // no child stays alive...
        foreach (Node node in _inventoryMenuInventorySlots.GetChildren())
        {
            node.QueueFree();
        }
        foreach (Node node in _gameplayOverlayHotbarSlots.GetChildren())
        {
            node.QueueFree();
        }
        // ...no child was hurt during those foreach loops

        Inventory inv = GameManager.Instance.Player.Inventory;
        _inventorySlots = new(inv.Capacity);

        Hotbar hotbar = GameManager.Instance.Player.Hotbar;
        _hotbarSlots = new(hotbar.Capacity);

        for (int i = 0; i < inv.Capacity; i++)
        {
            InventorySlot slot = _inventorySlotScene.Instantiate<InventorySlot>();
            _inventoryMenuInventorySlots.AddChild(slot);
            slot.Init(i);
            _inventorySlots.Add(slot);
        }
        for (int i = 0; i < hotbar.Capacity; i++)
        {
            HotbarSlot slot = _hotbarSlotScene.Instantiate<HotbarSlot>();
            _gameplayOverlayHotbarSlots.AddChild(slot);
            slot.Init(i);
            _hotbarSlots.Add(slot);
        }
    }

    private void UpdatePlayerHealthUI(float value)
    {
        ProgressBar progressBar = _gameplayOverlayPlayerHealthProgressBar;
        StyleBoxFlat stylebox = (StyleBoxFlat)progressBar.GetThemeStylebox("fill").Duplicate();

        float hue = Mathf.Remap(value, 0.0f, 1.0f, 0.0f, 0.35f);
        float saturation = 1.0f;
        float v = 0.85f;
        Color color = Color.FromHsv(hue, saturation, v);

        stylebox.BgColor = color;
        progressBar.AddThemeStyleboxOverride("fill", stylebox);
        double min = progressBar.MinValue;
        double max = progressBar.MaxValue;
        progressBar.Value = Mathf.Remap(value, 0.0f, 1.0f, min, max);

        float health = GameManager.Instance.Player.Health;
        float maxHealth = GameManager.Instance.Player.MaxHealth;
        _gameplayOverlayPlayerHealthLabel.Text = $"{health} / {maxHealth}";
        _gameplayOverlayPlayerHealthPercentageLabel.Text = $"{(int)(health / maxHealth * 100.0f)}%";
    }

    private void OnPlayerHealthChanged(float oldHealth, float newHealth)
    {
        Player player = GameManager.Instance.Player;
        float maxHealth = player.MaxHealth.Scaled;
        Tween tween = CreateTween()
            .SetEase(Tween.EaseType.Out)
            .SetTrans(Tween.TransitionType.Cubic);

        float value1 = Mathf.Remap(oldHealth, 0.0f, maxHealth, 0.0f, 1.0f);
        float value2 = Mathf.Remap(newHealth, 0.0f, maxHealth, 0.0f, 1.0f);

        tween.TweenMethod(Callable.From<float>(UpdatePlayerHealthUI), value1, value2, 0.75);
    }

    private void OnPlayerDied()
    {
        ShowMenu(_deathMenu);
    }

    private void OnHotbarSlotUpdated(int index, GunData data)
    {
        _hotbarSlots[index].UpdateData(data);
    }

    private void OnHotbarWeaponEquipped(GunData data)
    {
        // TODO: implement
    }

    private void OnHotbarWeaponUnequipped(GunData data)
    {
        // TODO: implement
    }

    private void OnInventoryOpened()
    {
        ShowMenu(_inventoryMenu);
    }

    private void OnInventoryClosed()
    {
        HideAllMenus();
    }

    private void OnInventorySlotUpdated(int index, GunData data)
    {
        _inventorySlots[index].UpdateData(data);
    }

    private void OnInventoryAmmoAmountChanged()
    {
        Inventory inv = GameManager.Instance.Player.Inventory;

        int lightBullets = inv.GetAmmo(AmmoType.Bullet, AmmoWeight.Light);
        int mediumBullets = inv.GetAmmo(AmmoType.Bullet, AmmoWeight.Medium);
        int heavyBullets = inv.GetAmmo(AmmoType.Bullet, AmmoWeight.Heavy);
        int lightShells = inv.GetAmmo(AmmoType.Shell, AmmoWeight.Light);
        int mediumShells = inv.GetAmmo(AmmoType.Shell, AmmoWeight.Medium);
        int heavyShells = inv.GetAmmo(AmmoType.Shell, AmmoWeight.Heavy);
        _gameplayOverlayPlayerBulletAmmoLabel.Text =
            $"Bullets  {lightBullets} L / {mediumBullets} M / {heavyBullets} H";
        _gameplayOverlayPlayerShellAmmoLabel.Text =
            $"Shells   {lightShells} L / {mediumShells} M {heavyShells} H";
    }

    private void OnWaveStarted(int waveNumber)
    {
        _gameplayOverlayCurrentWaveLabel.Text = $"Wave {waveNumber}";
    }

    private void OnScoreChanged(int newScore)
    {
        _gameplayOverlayScoreLabel.Text = $"Score: {newScore}";
    }

    private void OnHighScoreChanged(int newHighScore)
    {
        if (newHighScore > 0)
        {
            _mainMenuHighScoreLabel.Text = $"High Score: {newHighScore}";
            _gameplayOverlayHighScoreLabel.Text = $"Best: {newHighScore}";
        }
        else
        {
            _mainMenuHighScoreLabel.Text = "";
            _gameplayOverlayHighScoreLabel.Text = "";
        }
    }

    private void OnBestWaveChanged(int newBestWave)
    {
        if (newBestWave > 0)
        {
            _mainMenuBestWaveLabel.Text = $"Best Wave: {newBestWave}";
            _gameplayOverlayBestWaveLabel.Text = $"Best: {newBestWave}";
        }
        else
        {
            _mainMenuBestWaveLabel.Text = "";
            _gameplayOverlayBestWaveLabel.Text = "";
        }
    }

    private void OnPlaytimeChanged(double playtime)
    {
        if (playtime < 60.0)
        {
            // in seconds
            _mainMenuPlaytimeLabel.Text = $"Playtime: {playtime:F2}s";
        }
        else if (playtime < 3600.0)
        {
            // in minutes
            _mainMenuPlaytimeLabel.Text = $"Playtime: {playtime / 60.0:F1}m";
        }
        else
        {
            // in hours
            _mainMenuPlaytimeLabel.Text = $"Playtime: {playtime / 3600.0:F1}";
        }
    }

    private void OnEnemyKillCountChanged(int count)
    {
        _deathMenuEnemyKillCountLabel.Text = "Enemies killed: {count}";
    }

    private void OnGamePaused()
    {
        ShowMenu(_pauseMenu);
    }

    private void OnGameUnpaused()
    {
        HideAllMenus();
    }

    private void OnGameStarted()
    {
        HideAllMenus();
        ShowOverlay(_gameplayOverlay);
    }

    private void OnGameExited()
    {
        HideOverlay(_gameplayOverlay);
        HideAllMenus();
        ShowMenu(_mainMenu);
    }
}
