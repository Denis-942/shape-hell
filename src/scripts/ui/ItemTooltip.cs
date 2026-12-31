using System;
using System.Reflection.Metadata;
using Game.Enums;
using Game.Types;
using Godot;

namespace Game;

[GlobalClass]
public partial class ItemTooltip : Tooltip
{
    [Export]
    private Label _itemNameLabel;
    [Export]
    private RichTextLabel _itemLevelLabel;
    [Export]
    private RichTextLabel _rarityLabel;
    [Export]
    private RichTextLabel _fireTypeLabel;
    [Export]
    private RichTextLabel _damageLabel;
    [Export]
    private RichTextLabel _burstLabel;
    [Export]
    private RichTextLabel _rpmLabel;
    [Export]
    private RichTextLabel _ammoLabel;
    [Export]
    private RichTextLabel _ammoTypeLabel;
    [Export]
    private RichTextLabel _ammoWeightLabel;
    [Export]
    private RichTextLabel _reloadTimeLabel;
    [Export]
    private RichTextLabel _pierceLabel;
    [Export]
    private RichTextLabel _rangeLabel;
    [Export]
    private RichTextLabel _spreadLabel;


    public void Display(GunData data)
    {
        Show();
        _itemNameLabel.Text = data.WeaponName;
        _itemLevelLabel.Text = $"[color=cyan]Level {(int)data.Level}";

        string rarityColor = Constants.Colors.RarityColors[data.Rarity].ToHtml();
        string rarityString = Constants.Strings.RarityStrings[data.Rarity];
        _rarityLabel.Text = $"[color={rarityColor}]{rarityString}";

        string fireTypeString = Constants.Strings.FireTypeStrings[data.FireType];
        _fireTypeLabel.Text = fireTypeString;

        int padding = 34;
        string colorPrefix = "[color=#eee]";

        _damageLabel.Text = $"{colorPrefix}Damage[/color]".PadRight(padding) + $"{(float)data.Damage.Scaled:F1}";
        _burstLabel.Visible = data.FireType == Enums.FireType.Burst;
        _burstLabel.Text = $"{colorPrefix}Burst[/color]".PadRight(padding) + data.BurstCount;
        _rpmLabel.Text = $"{colorPrefix}Fire Rate[/color]".PadRight(padding) + $"{data.Rpm} [color=gray]rpm";

        _ammoLabel.Text = $"{colorPrefix}Ammo[/color]".PadRight(padding) + $"{data.Ammo} / {data.MaxAmmo}";
        string ammoTypeString = Constants.Strings.AmmoTypeStrings[data.AmmoType];
        _ammoTypeLabel.Text = ammoTypeString;
        string ammoWeightString = Constants.Strings.AmmoWeightStrings[data.AmmoWeight];
        _ammoWeightLabel.Text = ammoWeightString;

        _reloadTimeLabel.Text = $"{colorPrefix}Reload Time[/color]".PadRight(padding) + $"{data.ReloadTime:F2}[color=gray]s";
        _pierceLabel.Text = $"{colorPrefix}Pierce[/color]".PadRight(padding) + data.Pierce;
        _rangeLabel.Text = $"{colorPrefix}Range[/color]".PadRight(padding) + $"{data.BulletRange:F1} [color=gray]m";
        _spreadLabel.Text = $"{colorPrefix}Spread[/color]".PadRight(padding) + $"{data.SpreadAngle:F1}[color=gray]\u00B0";
    }
}
