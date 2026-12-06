using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using RPGGame.Content;
using RPGGame.Domain;
using RPGGame.Persistence;
using RPGGame.Presentation;
using RPGGame.Systems;

namespace RPGGame.Tests
{
    /// <summary>Headless load, fuzz and latency tests. Run with: dotnet run -c Release -- --stress</summary>
    public static class StressTests
    {
        private const int BattleCount      = 20_000;
        private const int PlaythroughCount = 2_000;
        private const int SaveLoadCount    = 2_000;

        /// <summary>Endless random input, mostly menu numbers mixed with hostile lines.</summary>
        private sealed class FuzzInput : TextReader
        {
            private static readonly string[] Junk =
                { "", " ", "abc", "-1", "99999999999999999999", "1.5", "\u001b[2J", "\0", new string('9', 4096) };
            private readonly Random _rng;
            public FuzzInput(int seed) => _rng = new Random(seed);
            public override string ReadLine() =>
                _rng.Next(10) == 0 ? Junk[_rng.Next(Junk.Length)] : _rng.Next(0, 8).ToString();
        }

        public static bool RunAll()
        {
            var report = new List<string>();
            var failures = new List<string>();
            var stdin = Console.In;
            var stdout = Console.Out;
            var speed = GameSettings.Speed;
            var language = L10n.Current;
            bool nonInteractive = Terminal.NonInteractive;

            try
            {
                Console.SetOut(TextWriter.Null);
                Console.SetIn(new FuzzInput(1234));
                GameSettings.Speed = TextSpeed.Instant;
                Terminal.NonInteractive = true;

                Battles(report, failures);
                Playthroughs(report, failures);
                SaveLoad(report, failures);
                TurnLatency(report, failures);
            }
            finally
            {
                Console.SetIn(stdin);
                Console.SetOut(stdout);
                GameSettings.Speed = speed;
                L10n.Current = language;
                Terminal.NonInteractive = nonInteractive;
            }

            Console.WriteLine("  壓力測試結果");
            report.ForEach(line => Console.WriteLine("  " + line));
            failures.ForEach(line => Console.WriteLine("  ✘ " + line));
            Console.WriteLine(failures.Count == 0 ? "  ✔ 全部通過" : $"  ✘ 失敗 {failures.Count} 項");
            return failures.Count == 0;
        }

        private static Player NewPlayer(Random rng)
        {
            var player = new Player("stress");
            ClassDefinitions.ApplyStartingBonus(player, ClassDefinitions.FromMenuChoice(rng.Next(1, 6)));
            player.InitClassSkills();
            return player;
        }

        private static void Battles(List<string> report, List<string> failures)
        {
            var rng = new Random(7);
            var factories = new Func<Random, Enemy>[]
            {
                Enemy.GetRandomTier1Enemy, Enemy.GetRandomTier2EnemyA,
                Enemy.GetRandomTier2EnemyB, Enemy.GetRandomTier3Enemy,
                _ => Enemy.CreateDemonKing()
            };

            var player = NewPlayer(rng);
            long before = GC.GetTotalMemory(forceFullCollection: true);
            var watch = Stopwatch.StartNew();
            for (int i = 0; i < BattleCount; i++)
            {
                if (!player.IsAlive || player.Level >= 8) player = NewPlayer(rng);
                new BattleSystem(player, rng).StartBattle(factories[rng.Next(factories.Length)](rng));
                if (player.HP < 0 || player.HP > player.MaxHP || player.MP < 0 || player.MP > player.MaxMP || player.RageEnergy < 0)
                {
                    failures.Add($"第 {i} 場戰鬥後數值越界 HP={player.HP}/{player.MaxHP} MP={player.MP}/{player.MaxMP}");
                    break;
                }
            }
            watch.Stop();
            long growth = GC.GetTotalMemory(forceFullCollection: true) - before;

            report.Add($"戰鬥：{BattleCount} 場，{watch.Elapsed.TotalSeconds:F2} 秒，{BattleCount / watch.Elapsed.TotalSeconds:F0} 場/秒，記憶體增長 {growth / 1024} KB");
            if (growth > 5 * 1024 * 1024) failures.Add("疑似記憶體洩漏");
        }

        private static void Playthroughs(List<string> report, List<string> failures)
        {
            var rng = new Random(11);
            int completed = 0;
            var watch = Stopwatch.StartNew();
            for (int i = 0; i < PlaythroughCount; i++)
            {
                L10n.Current = (Language)(i % 3);
                var player = NewPlayer(rng);
                var story = new StoryManager(player, new BattleSystem(player, rng), rng);
                try
                {
                    story.PlayChapter1();
                    if (!story.GameOverTriggered) story.PlayChapter2();
                    if (!story.GameOverTriggered) story.PlayChapter3();
                    if (!story.GameOverTriggered) completed++;
                }
                catch (Exception ex)
                {
                    failures.Add($"第 {i} 輪遊戲例外：{ex.GetType().Name}: {ex.Message}");
                    break;
                }
            }
            report.Add($"完整流程模糊測試：{PlaythroughCount} 輪（通關 {completed}），{watch.Elapsed.TotalSeconds:F2} 秒");
        }

        private static void SaveLoad(List<string> report, List<string> failures)
        {
            var dir = Directory.CreateTempSubdirectory("rpg_stress_");
            try
            {
                var service = new SaveGameService(Path.Combine(dir.FullName, SaveGameService.DefaultSaveFile));
                var player = NewPlayer(new Random(3));
                var watch = Stopwatch.StartNew();
                for (int i = 0; i < SaveLoadCount; i++)
                {
                    service.Save(player, 2);
                    service.Load();
                }
                double ms = watch.Elapsed.TotalMilliseconds / SaveLoadCount;
                report.Add($"存讀檔：{SaveLoadCount} 次循環，平均 {ms:F2} ms");
                if (ms > 50) failures.Add("存讀檔過慢");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                failures.Add($"存讀檔例外：{ex.GetType().Name}");
            }
            finally { dir.Delete(recursive: true); }
        }

        private static void TurnLatency(List<string> report, List<string> failures)
        {
            var player = new Player("latency");
            var enemy = Enemy.CreateDemonKing();
            var watch = Stopwatch.StartNew();
            AnimationSystem.AnimatePlayerAttack(player, enemy);
            AnimationSystem.AnimateEnemyAttack(enemy, player, isSpecial: true);
            AnimationSystem.AnimateBerserkActivation(player);
            AnimationSystem.AnimateEnemyDeath(enemy);
            Utils.Pause(800);
            double ms = watch.Elapsed.TotalMilliseconds;
            report.Add($"「瞬間」模式動畫延遲：{ms:F1} ms");
            if (ms > 100) failures.Add("瞬間模式仍有明顯延遲");
        }
    }
}
