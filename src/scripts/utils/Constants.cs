using System.Collections.Frozen;
using System.Collections.Generic;
using Game.Types;
using Godot;
using Game.Enums;

namespace Utils.Constants
{
    public static class ErrorMessages
    {
        public static string INDEX_OUT_OF_BOUNDS(int index) => $"Index '{index}' is out of bounds";
        public static string INDEX_OUT_OF_BOUNDS<T>(int index, ICollection<T> collection) =>
            $"Index {index} in collection of type {collection.GetType()} is out of bounds";
        public static string NULL_ARGUMENT(string argName, System.Type argType) =>
            $"Argument '{argName}' of type {argType} is null";
        public static string NULL_VARIABLE(string varName, System.Type varType) =>
            $"Variable '{varName}' of type {varType} is null";
    }
}

namespace Game.Constants
{
    public static class ErrorMessages
    {
        public static string STORAGE_FULL<T>(Storage<T> storage) where T : class =>
            $"Storage '{storage}' is full";

        public static string SLOT_IN_USE<T>(int index, Storage<T> storage) where T : class =>
            $"Slot at index '{index}' in storage '{storage}' is already in use";

        public static string SLOT_EMPTY<T>(int index, Storage<T> storage) where T : class =>
            $"Slot at index '{index}' in storage '{storage}' is empty";
    }

    public static class Colors
    {
        public static FrozenDictionary<Rarity, Color> RarityColors = new Dictionary<Rarity, Color>
        {
            [Rarity.Common] = Godot.Colors.LightBlue,
            [Rarity.Uncommon] = Godot.Colors.LightGreen,
            [Rarity.Rare] = Godot.Colors.DeepSkyBlue,
            [Rarity.Epic] = Godot.Colors.Purple,
            [Rarity.Legendary] = Godot.Colors.Gold,
        }.ToFrozenDictionary();
    }

    public static class Strings
    {
        public static FrozenDictionary<Rarity, string> RarityStrings = new Dictionary<Rarity, string>
        {
            [Rarity.Common] = "Common",
            [Rarity.Uncommon] = "Uncommon",
            [Rarity.Rare] = "Rare",
            [Rarity.Epic] = "Epic",
            [Rarity.Legendary] = "Legendary",
        }.ToFrozenDictionary();

        public static FrozenDictionary<FireType, string> FireTypeStrings = new Dictionary<FireType, string>
        {
            [FireType.Single] = "Single Fire",
            [FireType.Burst] = "Burst Fire",
            [FireType.Shotgun] = "Shotgun",
        }.ToFrozenDictionary();

        public static FrozenDictionary<AmmoType, string> AmmoTypeStrings = new Dictionary<AmmoType, string>
        {
            [AmmoType.Bullet] = "Bullet",
            [AmmoType.Shell] = "Shell",
        }.ToFrozenDictionary();

        public static FrozenDictionary<AmmoWeight, string> AmmoWeightStrings = new Dictionary<AmmoWeight, string>
        {
            [AmmoWeight.Light] = "Light",
            [AmmoWeight.Medium] = "Medium",
            [AmmoWeight.Heavy] = "Heavy",
        }.ToFrozenDictionary();
    }

    public static class ActionIds
    {
        public const int ItemEquipId = 0;
        public const int ItemUnequipId = 1;
        public const int ItemDeleteId = 2;
    }
}
