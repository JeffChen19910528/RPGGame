using System;
using System.IO;
using System.Text.Json;
using RPGGame.Domain;

namespace RPGGame.Persistence
{
    public class EquipmentData
    {
        public string Name { get; set; } = "";
        public int AtkBonus { get; set; }
        public int DefBonus { get; set; }
        public int HpBonus { get; set; }
    }

    public class SaveData
    {
        public int Version { get; set; } = GameConstants.SaveVersion;
        public string PlayerName { get; set; } = "";
        public int Level { get; set; }
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int MP { get; set; }
        public int MaxMP { get; set; }
        public int BaseAttack { get; set; }
        public int BaseDefense { get; set; }
        public int EXP { get; set; }
        public int EXPToNextLevel { get; set; }
        public int CorruptionLevel { get; set; }
        public bool AcceptedDark { get; set; }
        public bool HelpedVillager { get; set; }
        public int BerserkUses { get; set; }
        public int ClassId { get; set; }
        public int CurrentChapter { get; set; }
        // Optional: absent in saves written before equipment was persisted.
        public EquipmentData? Weapon { get; set; }
        public EquipmentData? Armor { get; set; }
    }

    /// <summary>Owns the save file: reading/writing JSON and rebuilding a Player from it.</summary>
    public class SaveGameService
    {
        public const string DefaultSaveFile = "savegame.json";
        public const int MaxSaveFileBytes = 64 * 1024;

        private const int MaxStat     = 100_000;
        private const int MaxProgress = 1_000_000_000;
        private const int MaxLevel    = 999;
        private const int MaxItemName = 64;

        private static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };

        private readonly string _path;

        public SaveGameService(string path = DefaultSaveFile) => _path = path;

        public bool HasSave() => File.Exists(_path);

        public void Delete()
        {
            if (File.Exists(_path))
                File.Delete(_path);
        }

        /// <summary>Moves an unreadable save aside so a new game does not silently destroy it.</summary>
        public void Quarantine()
        {
            if (File.Exists(_path))
                File.Move(_path, _path + ".corrupt", overwrite: true);
        }

        /// <summary>Writes to a temporary file first, so an interrupted save never truncates the previous one.</summary>
        public void Save(Player player, int chapter)
        {
            var data = new SaveData
            {
                Version         = GameConstants.SaveVersion,
                PlayerName      = player.Name,
                Level           = player.Level,
                HP              = player.HP,
                MaxHP           = player.MaxHP,
                MP              = player.MP,
                MaxMP           = player.MaxMP,
                BaseAttack      = player.BaseAttack,
                BaseDefense     = player.BaseDefense,
                EXP             = player.EXP,
                EXPToNextLevel  = player.EXPToNextLevel,
                CorruptionLevel = player.CorruptionLevel,
                AcceptedDark    = player.AcceptedDarkPower,
                HelpedVillager  = player.HelpedVillager,
                BerserkUses     = player.TotalBerserkUses,
                ClassId         = (int)player.Class,
                CurrentChapter  = chapter,
                Weapon          = ToData(player.Weapon),
                Armor           = ToData(player.Armor)
            };

            string temp = $"{_path}.{Path.GetRandomFileName()}.tmp";
            try
            {
                File.WriteAllText(temp, JsonSerializer.Serialize(data, WriteOptions));
                File.Move(temp, _path, overwrite: true);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        /// <summary>
        /// Reads and validates the save file. Throws <see cref="InvalidDataException"/> or
        /// <see cref="JsonException"/> on bad content — caller decides how to report that.
        /// </summary>
        public (Player Player, int Chapter) Load()
        {
            var data = JsonSerializer.Deserialize<SaveData>(ReadBounded())
                ?? throw new InvalidDataException("存檔資料無效");

            Validate(data);
            return (BuildPlayerFromSave(data), data.CurrentChapter);
        }

        private ReadOnlySpan<byte> ReadBounded()
        {
            using var stream = File.OpenRead(_path);
            // Read at most one byte past the limit, regardless of the length the file system reports.
            var buffer = new byte[MaxSaveFileBytes + 1];
            int length = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
            if (length > MaxSaveFileBytes)
                throw new InvalidDataException("存檔檔案過大");

            var bytes = new ReadOnlySpan<byte>(buffer, 0, length);
            return bytes.StartsWith("﻿"u8) ? bytes[3..] : bytes;
        }

        private static void Validate(SaveData d)
        {
            Require(d.Version == GameConstants.SaveVersion, nameof(d.Version));
            Require(TextSanitizer.CleanName(d.PlayerName).Length > 0, nameof(d.PlayerName));
            Require(Enum.IsDefined((PlayerClass)d.ClassId), nameof(d.ClassId));
            InRange(d.CurrentChapter, 2, 3, nameof(d.CurrentChapter));
            InRange(d.Level, 1, MaxLevel, nameof(d.Level));
            InRange(d.MaxHP, 1, MaxStat, nameof(d.MaxHP));
            InRange(d.HP, 1, d.MaxHP, nameof(d.HP));
            InRange(d.MaxMP, 0, MaxStat, nameof(d.MaxMP));
            InRange(d.MP, 0, d.MaxMP, nameof(d.MP));
            InRange(d.BaseAttack, 0, MaxStat, nameof(d.BaseAttack));
            InRange(d.BaseDefense, 0, MaxStat, nameof(d.BaseDefense));
            InRange(d.EXP, 0, MaxProgress, nameof(d.EXP));
            InRange(d.EXPToNextLevel, 1, MaxProgress, nameof(d.EXPToNextLevel));
            InRange(d.CorruptionLevel, 0, MaxStat, nameof(d.CorruptionLevel));
            InRange(d.BerserkUses, 0, MaxStat, nameof(d.BerserkUses));
            ValidateItem(d.Weapon, nameof(d.Weapon));
            ValidateItem(d.Armor, nameof(d.Armor));
        }

        private static void ValidateItem(EquipmentData? item, string field)
        {
            if (item == null) return;
            Require(TextSanitizer.CleanName(item.Name, MaxItemName).Length > 0, field);
            InRange(item.AtkBonus, 0, MaxStat, field);
            InRange(item.DefBonus, 0, MaxStat, field);
            InRange(item.HpBonus, 0, MaxStat, field);
        }

        private static void InRange(int value, int min, int max, string field) =>
            Require(value >= min && value <= max, field);

        private static void Require(bool condition, string field)
        {
            if (!condition) throw new InvalidDataException($"存檔欄位無效: {field}");
        }

        private static EquipmentData? ToData(Equipment? e) => e == null ? null
            : new EquipmentData { Name = e.Name, AtkBonus = e.AtkBonus, DefBonus = e.DefBonus, HpBonus = e.HpBonus };

        private static Equipment? FromData(EquipmentData? d) => d == null ? null
            : new Equipment(TextSanitizer.CleanName(d.Name, MaxItemName), d.AtkBonus, d.DefBonus, d.HpBonus);

        private static Player BuildPlayerFromSave(SaveData d)
        {
            var p = new Player(TextSanitizer.CleanName(d.PlayerName))
            {
                Level             = d.Level,
                HP                = d.HP,
                MaxHP             = d.MaxHP,
                MP                = d.MP,
                MaxMP             = d.MaxMP,
                BaseAttack        = d.BaseAttack,
                BaseDefense       = d.BaseDefense,
                EXP               = d.EXP,
                EXPToNextLevel    = d.EXPToNextLevel,
                CorruptionLevel   = d.CorruptionLevel,
                AcceptedDarkPower = d.AcceptedDark,
                HelpedVillager    = d.HelpedVillager,
                TotalBerserkUses  = d.BerserkUses,
                Class             = (PlayerClass)d.ClassId,
                Weapon            = FromData(d.Weapon),
                Armor             = FromData(d.Armor)
            };

            p.InitClassSkills();
            return p;
        }
    }
}
