using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using RPGGame.Domain;
using RPGGame.Persistence;
using RPGGame.Presentation;

namespace RPGGame.Tests
{
    public static class GameTests
    {
        private static int _passed;
        private static int _failed;
        private static readonly List<string> _failures = new();

        public static bool RunAll()
        {
            Terminal.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ╔════════════════════════════════════════════╗");
            Console.WriteLine("  ║          RPGGame 自動測試套件              ║");
            Console.WriteLine("  ╚════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            TestAllEnemies();
            TestRandomPools();
            TestPlayerCreation();
            TestBattleBasics();
            TestEnemyStatusEffects();
            TestNewEnemies();
            TestTier3Pool();
            TestUltraSkills();
            TestSkillIsUltraFlag();
            TestGameConstants();
            TestNameSanitizer();
            TestSaveSecurity();
            TestSaveRoundTrip();
            TestEnemyArtLookup();
            TestInputClosed();

            PrintSummary();
            return _failed == 0;
        }

        // ── Security / Persistence Tests ──────────────────────────────────

        private static void TestNameSanitizer()
        {
            Console.WriteLine("  [輸入清理測試]");
            Assert("移除 ANSI 跳脫字元", !TextSanitizer.CleanName("\u001b[2Jevil\u0007").Contains('\u001b'));
            Assert("移除雙向覆寫字元",   TextSanitizer.CleanName("a\u202Eb") == "ab");
            Assert("長度上限",           TextSanitizer.CleanName(new string('a', 500)).Length == GameConstants.MaxPlayerNameLength);
            Assert("不切斷代理對",       TextSanitizer.CleanName("abcdefghijklmno\U0001F600") == "abcdefghijklmno");
            Assert("空白名稱視為空",     TextSanitizer.CleanName("   ") == "");
            Assert("保留中日文",         TextSanitizer.CleanName("勇者 ゆうしゃ") == "勇者 ゆうしゃ");
            Console.WriteLine();
        }

        private static void TestSaveSecurity()
        {
            Console.WriteLine("  [惡意存檔測試]");
            WithTempSave((service, path) =>
            {
                var cases = new (string label, string field, JsonNode? value)[]
                {
                    ("名稱為 null",     "PlayerName",     null),
                    ("名稱只有控制碼",  "PlayerName",     "\u001b\u0007"),
                    ("不存在的職業",    "ClassId",        999),
                    ("不存在的章節",    "CurrentChapter", 99),
                    ("版本不符",        "Version",        12345),
                    ("等級溢位",        "Level",          int.MaxValue),
                    ("負數最大 HP",     "MaxHP",          -1),
                    ("HP 超過上限",     "HP",             int.MaxValue),
                    ("攻擊力溢位",      "BaseAttack",     int.MaxValue),
                    ("升級經驗為 0",    "EXPToNextLevel", 0),
                };
                foreach (var (label, field, value) in cases)
                {
                    service.Save(new Player("x"), 2);
                    var json = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
                    json[field] = value;
                    File.WriteAllText(path, json.ToJsonString());
                    Assert($"拒絕：{label}", Rejects(service));
                }

                File.WriteAllText(path, "{\"PlayerName\":\"" + new string('A', 5_000_000) + "\"}");
                Assert("拒絕：超大存檔", Rejects(service));
                File.WriteAllText(path, "{ not json");
                Assert("拒絕：格式錯誤", Rejects(service));
                File.WriteAllText(path, "null");
                Assert("拒絕：null 內容", Rejects(service));

                service.Quarantine();
                Assert("損壞存檔會保留備份", !service.HasSave() && File.Exists(path + ".corrupt"));

                service.Save(new Player("x"), 2);
                var named = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
                named["PlayerName"] = "\u001b]0;pwned\u0007Bob";
                File.WriteAllText(path, named.ToJsonString());
                Assert("存檔名稱載入時清理", !service.Load().Player.Name.Any(char.IsControl));
            });
            Console.WriteLine();
        }

        private static void TestSaveRoundTrip()
        {
            Console.WriteLine("  [存讀檔往返測試]");
            WithTempSave((service, path) =>
            {
                var p = new Player("勇者") { Level = 5, Class = PlayerClass.Mage };
                p.InitClassSkills();
                p.EquipWeapon(new Equipment("淨化聖劍", atk: 10, def: 2));
                p.EquipArmor(new Equipment("林中鐵甲", def: 4, hp: 10));
                service.Save(p, 3);
                var (loaded, chapter) = service.Load();
                Assert("章節保留",       chapter == 3);
                Assert("武器保留",       loaded.Weapon?.AtkBonus == 10 && loaded.Attack == p.Attack);
                Assert("防具保留",       loaded.Armor?.DefBonus == 4 && loaded.Defense == p.Defense);
                Assert("技能依等級重建", loaded.Skills.Count == 7);
                Assert("沒有殘留暫存檔", Directory.GetFiles(Path.GetDirectoryName(path)!, "*.tmp").Length == 0);

                File.WriteAllText(path, "{\"PlayerName\":\"old\",\"Level\":1,\"HP\":50,\"MaxHP\":100,\"MP\":1,\"MaxMP\":60," +
                    "\"BaseAttack\":15,\"BaseDefense\":8,\"EXP\":0,\"EXPToNextLevel\":100,\"ClassId\":2,\"CurrentChapter\":2}",
                    new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
                Assert("相容舊版存檔(含 BOM)", service.Load().Player.Name == "old");
            });
            Console.WriteLine();
        }

        private static void TestEnemyArtLookup()
        {
            Console.WriteLine("  [敵人美術查表測試]");
            Assert("有專屬美術",   AsciiArt.GetEnemyArt(Enemy.CreateSlime()) == AsciiArt.SlimeNormal);
            Assert("狀態切換",     AsciiArt.GetEnemyArt(Enemy.CreateDemonKing(), "dead") == AsciiArt.DemonKingDead);
            Assert("無美術用佔位", AsciiArt.GetEnemyArt(Enemy.CreateFrostWitch())[0].Contains("冰霜女巫"));
            Console.WriteLine();
        }

        private static void TestInputClosed()
        {
            Console.WriteLine("  [輸入中斷測試]");
            var input = Console.In;
            var output = Console.Out;
            bool ended = false;
            try
            {
                Console.SetIn(TextReader.Null);
                Console.SetOut(TextWriter.Null);
                Utils.GetChoice("x", 1, 2);
            }
            catch (InputClosedException) { ended = true; }
            finally
            {
                Console.SetIn(input);
                Console.SetOut(output);
            }
            Assert("stdin 關閉時結束而非無窮迴圈", ended);
            Console.WriteLine();
        }

        private static bool Rejects(SaveGameService service)
        {
            try { service.Load(); return false; }
            catch (Exception ex) when (ex is InvalidDataException or System.Text.Json.JsonException) { return true; }
        }

        private static void WithTempSave(Action<SaveGameService, string> test)
        {
            var dir = Directory.CreateTempSubdirectory("rpg_test_");
            try
            {
                string path = Path.Combine(dir.FullName, SaveGameService.DefaultSaveFile);
                test(new SaveGameService(path), path);
            }
            finally { dir.Delete(recursive: true); }
        }

        // ── Enemy Factory Tests ───────────────────────────────────────────

        private static void TestAllEnemies()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  [敵人工廠測試]");
            Console.ResetColor();

            var enemies = new (string label, Func<Enemy> factory, int expectedHp, int expectedAtk)[]
            {
                ("史萊姆",       Enemy.CreateSlime,            45,  8),
                ("哥布林騎士",   Enemy.CreateGoblinKnight,     85, 14),
                ("骷髏弓手",     Enemy.CreateSkeletonArcher,   60, 13),
                ("毒沼蜥蜴",     Enemy.CreatePoisonLizard,     75, 15),
                ("暗影幽靈",     Enemy.CreateShadowWraith,     70, 18),
                ("黑暗聖騎士",   Enemy.CreateDarkPaladin,     140, 23),
                ("魔王・夜陌魯斯", Enemy.CreateDemonKing,     260, 28),
                // new enemies
                ("水晶蜘蛛",     Enemy.CreateCrystalSpider,   55, 11),
                ("吸血蝙蝠群",   Enemy.CreateVampireBatSwarm, 50, 10),
                ("冰霜女巫",     Enemy.CreateFrostWitch,      80, 17),
                ("憤怒石像",     Enemy.CreateAngryGolem,     120, 20),
                ("腐化樹妖",     Enemy.CreateCorruptedTreant, 95, 16),
                ("魔族哨兵",     Enemy.CreateDemonSoldier,    65, 12),
            };

            foreach (var (label, factory, hp, atk) in enemies)
            {
                var e = factory();
                Assert($"{label} HP={hp}",  e.MaxHP == hp);
                Assert($"{label} ATK={atk}", e.Attack == atk);
                Assert($"{label} IsAlive",   e.IsAlive);
                Assert($"{label} Name非空",  !string.IsNullOrEmpty(e.Name));
            }

            // Verify special attacks on new enemies
            var specials = new (string name, Func<Enemy> f)[]
            {
                ("水晶蜘蛛",   Enemy.CreateCrystalSpider),
                ("吸血蝙蝠群", Enemy.CreateVampireBatSwarm),
                ("冰霜女巫",   Enemy.CreateFrostWitch),
                ("憤怒石像",   Enemy.CreateAngryGolem),
                ("腐化樹妖",   Enemy.CreateCorruptedTreant),
                ("魔族哨兵",   Enemy.CreateDemonSoldier),
            };
            foreach (var (name, f) in specials)
            {
                var e = f();
                Assert($"{name} HasSpecial", e.HasSpecial);
                Assert($"{name} SpecialName非空", !string.IsNullOrEmpty(e.SpecialName));
                Assert($"{name} SpecialDmg>0",    e.SpecialDamage > 0);
                Assert($"{name} SpecialChance>0",  e.SpecialChance > 0);
            }

            Console.WriteLine();
        }

        // ── Random Pool Tests ─────────────────────────────────────────────

        private static void TestRandomPools()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  [隨機遭遇池測試]");
            Console.ResetColor();

            var rng = new Random(42);
            const int iterations = 200;

            var tier1Names = new HashSet<string>();
            var tier2ANames = new HashSet<string>();
            var tier2BNames = new HashSet<string>();

            for (int i = 0; i < iterations; i++)
            {
                tier1Names.Add(Enemy.GetRandomTier1Enemy(rng).Name);
                tier2ANames.Add(Enemy.GetRandomTier2EnemyA(rng).Name);
                tier2BNames.Add(Enemy.GetRandomTier2EnemyB(rng).Name);
            }

            // Tier 1 should include all 4 enemies
            Assert("Tier1 含史萊姆",     tier1Names.Contains("史萊姆"));
            Assert("Tier1 含骷髏弓手",   tier1Names.Contains("骷髏弓手"));
            Assert("Tier1 含水晶蜘蛛",   tier1Names.Contains("水晶蜘蛛"));
            Assert("Tier1 含吸血蝙蝠群", tier1Names.Contains("吸血蝙蝠群"));

            // Tier 2A should include 3 enemies
            Assert("Tier2A 含哥布林騎士", tier2ANames.Contains("哥布林騎士"));
            Assert("Tier2A 含毒沼蜥蜴",   tier2ANames.Contains("毒沼蜥蜴"));
            Assert("Tier2A 含冰霜女巫",   tier2ANames.Contains("冰霜女巫"));

            // Tier 2B should include 3 enemies
            Assert("Tier2B 含暗影幽靈",   tier2BNames.Contains("暗影幽靈"));
            Assert("Tier2B 含腐化樹妖",   tier2BNames.Contains("腐化樹妖"));
            Assert("Tier2B 含憤怒石像",   tier2BNames.Contains("憤怒石像"));

            Console.WriteLine();
        }

        // ── Player Creation Tests ─────────────────────────────────────────

        private static void TestPlayerCreation()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  [玩家創建測試]");
            Console.ResetColor();

            var classes = new[] {
                PlayerClass.Warrior, PlayerClass.Mage, PlayerClass.Assassin,
                PlayerClass.Paladin, PlayerClass.Ranger
            };

            foreach (var cls in classes)
            {
                var p = new Player("測試者") { Class = cls };
                p.InitClassSkills();
                Assert($"{cls} HP>0",        p.MaxHP > 0);
                Assert($"{cls} MP>0",        p.MaxMP > 0);
                Assert($"{cls} ATK>0",       p.BaseAttack > 0);
                Assert($"{cls} 腐化值初始=0", p.CorruptionLevel == 0);
                Assert($"{cls} ClassTitle非空", !string.IsNullOrEmpty(p.ClassTitle));
            }

            Console.WriteLine();
        }

        // ── Battle Basic Tests ────────────────────────────────────────────

        private static void TestBattleBasics()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  [戰鬥基礎測試]");
            Console.ResetColor();

            var e = Enemy.CreateSlime();
            int before = e.HP;
            int actual = e.TakeDamage(20);
            Assert("史萊姆受傷後HP降低", e.HP < before);
            Assert("實際傷害>=1",        actual >= 1);
            Assert("實際傷害計算正確",   e.HP == before - actual);

            // Burn test
            e.ApplyBurn(5, 3);
            Assert("燃燒狀態啟動",  e.IsBurning);
            Assert("燃燒回合=3",    e.BurnTurns == 3);
            int burnDmg = e.TickBurn();
            Assert("燃燒傷害=5",    burnDmg == 5);
            Assert("燃燒回合剩2",   e.BurnTurns == 2);

            // Stun test
            var e2 = Enemy.CreateGoblinKnight();
            e2.ApplyStun(2);
            Assert("眩暈狀態啟動",    e2.IsStunned);
            Assert("眩暈第一回合=true", e2.TickStun());
            Assert("眩暈剩1回合",      e2.StunTurns == 1);
            Assert("眩暈第二回合=true", e2.TickStun());
            Assert("眩暈已解除",       !e2.IsStunned);

            // Death test
            var e3 = Enemy.CreateVampireBatSwarm();
            e3.TakeDamage(9999);
            Assert("吸血蝙蝠群可被擊殺", !e3.IsAlive);
            Assert("死亡後HP=0",         e3.HP == 0);

            Console.WriteLine();
        }

        // ── Enemy Status Effect Edge Cases ────────────────────────────────

        private static void TestEnemyStatusEffects()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  [狀態效果邊界測試]");
            Console.ResetColor();

            // Burn expires correctly
            var e = Enemy.CreateCrystalSpider();
            e.ApplyBurn(3, 1);
            e.TickBurn();
            Assert("燃燒一回合後自然消除", !e.IsBurning);

            // TakeDamage minimum = 1 (high defense vs low attack)
            var golem = Enemy.CreateAngryGolem(); // def=8
            int dmg = golem.TakeDamage(5); // 5-8 = -3 → should be 1
            Assert("最低傷害=1", dmg == 1);

            // HP never goes below 0
            var witch = Enemy.CreateFrostWitch();
            witch.TakeDamage(99999);
            Assert("HP不會低於0", witch.HP == 0);

            // New enemies have valid NameColor
            var newEnemies = new Func<Enemy>[]
            {
                Enemy.CreateCrystalSpider, Enemy.CreateVampireBatSwarm,
                Enemy.CreateFrostWitch,    Enemy.CreateAngryGolem,
                Enemy.CreateCorruptedTreant, Enemy.CreateDemonSoldier
            };
            foreach (var f in newEnemies)
            {
                var en = f();
                Assert($"{en.Name} NameColor有效", Enum.IsDefined(typeof(ConsoleColor), en.NameColor));
            }

            Console.WriteLine();
        }

        // ── New Enemy Tests ───────────────────────────────────────────────

        private static void TestNewEnemies()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  [新怪物測試]");
            Console.ResetColor();

            var newEnemies = new (string label, Func<Enemy> factory, int expectedHp, int expectedAtk, string specialName)[]
            {
                ("石化蛇王",   Enemy.CreateSerpentKing,     88,  16, "石化毒液"),
                ("深淵惡魔",   Enemy.CreateAbyssDemon,     105,  20, "魂魄吞噬"),
                ("幽靈騎士",   Enemy.CreatePhantomKnight,  110,  21, "虛空斬"),
                ("腐化主教",   Enemy.CreateCorruptedBishop,130,  22, "黑暗詛咒"),
            };

            foreach (var (label, factory, hp, atk, specialName) in newEnemies)
            {
                var e = factory();
                Assert($"{label} HP={hp}",              e.MaxHP == hp);
                Assert($"{label} ATK={atk}",            e.Attack == atk);
                Assert($"{label} IsAlive",              e.IsAlive);
                Assert($"{label} Name非空",             !string.IsNullOrEmpty(e.Name));
                Assert($"{label} Description非空",      !string.IsNullOrEmpty(e.Description));
                Assert($"{label} HasSpecial",           e.HasSpecial);
                Assert($"{label} SpecialName={specialName}", e.SpecialName == specialName);
                Assert($"{label} SpecialDmg>0",         e.SpecialDamage > 0);
                Assert($"{label} SpecialChance>0",      e.SpecialChance > 0);
                Assert($"{label} NameColor有效",        Enum.IsDefined(typeof(ConsoleColor), e.NameColor));
            }

            // Verify defense values are set
            Assert("石化蛇王 DEF=5",    Enemy.CreateSerpentKing().Defense == 5);
            Assert("深淵惡魔 DEF=6",    Enemy.CreateAbyssDemon().Defense == 6);
            Assert("幽靈騎士 DEF=10",   Enemy.CreatePhantomKnight().Defense == 10);
            Assert("腐化主教 DEF=9",    Enemy.CreateCorruptedBishop().Defense == 9);

            // Verify EXP rewards are positive
            Assert("石化蛇王 EXP>0",    Enemy.CreateSerpentKing().EXPReward > 0);
            Assert("深淵惡魔 EXP>0",    Enemy.CreateAbyssDemon().EXPReward > 0);
            Assert("幽靈騎士 EXP>0",    Enemy.CreatePhantomKnight().EXPReward > 0);
            Assert("腐化主教 EXP>0",    Enemy.CreateCorruptedBishop().EXPReward > 0);

            Console.WriteLine();
        }

        // ── Tier3 Pool Tests ──────────────────────────────────────────────

        private static void TestTier3Pool()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  [Tier3 遭遇池測試]");
            Console.ResetColor();

            var rng = new Random(99);
            const int iterations = 200;
            var tier3Names = new HashSet<string>();
            var tier2ANames = new HashSet<string>();
            var tier2BNames = new HashSet<string>();

            for (int i = 0; i < iterations; i++)
            {
                tier3Names.Add(Enemy.GetRandomTier3Enemy(rng).Name);
                tier2ANames.Add(Enemy.GetRandomTier2EnemyA(rng).Name);
                tier2BNames.Add(Enemy.GetRandomTier2EnemyB(rng).Name);
            }

            // Tier3 should include both enemies
            Assert("Tier3 含幽靈騎士",   tier3Names.Contains("幽靈騎士"));
            Assert("Tier3 含腐化主教",   tier3Names.Contains("腐化主教"));

            // Tier2A should now include 4 enemies (石化蛇王 added)
            Assert("Tier2A 含石化蛇王",  tier2ANames.Contains("石化蛇王"));
            Assert("Tier2A 含哥布林騎士", tier2ANames.Contains("哥布林騎士"));
            Assert("Tier2A 含毒沼蜥蜴",  tier2ANames.Contains("毒沼蜥蜴"));
            Assert("Tier2A 含冰霜女巫",  tier2ANames.Contains("冰霜女巫"));

            // Tier2B should now include 4 enemies (深淵惡魔 added)
            Assert("Tier2B 含深淵惡魔",  tier2BNames.Contains("深淵惡魔"));
            Assert("Tier2B 含暗影幽靈",  tier2BNames.Contains("暗影幽靈"));
            Assert("Tier2B 含腐化樹妖",  tier2BNames.Contains("腐化樹妖"));
            Assert("Tier2B 含憤怒石像",  tier2BNames.Contains("憤怒石像"));

            Console.WriteLine();
        }

        // ── Ultra Skill Tests ─────────────────────────────────────────────

        private static void TestUltraSkills()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  [究極技能測試]");
            Console.ResetColor();

            var classes = new[] {
                PlayerClass.Warrior, PlayerClass.Mage, PlayerClass.Assassin,
                PlayerClass.Paladin, PlayerClass.Ranger
            };

            foreach (var cls in classes)
            {
                var ultra = SkillSystem.GetUltraSkills(cls);
                Assert($"{cls} 究極技能數量=1",      ultra.Count == 1);
                Assert($"{cls} 究極技能名稱非空",    !string.IsNullOrEmpty(ultra[0].Name));
                Assert($"{cls} 究極技能描述非空",    !string.IsNullOrEmpty(ultra[0].Description));
                Assert($"{cls} 究極技能IsUltra=true", ultra[0].IsUltra);

                if (cls != PlayerClass.Paladin)
                    Assert($"{cls} 究極技能傷害倍率>3.0", ultra[0].DamageMultiplier > 3.0);
                else
                    Assert($"{cls} Paladin究極技能治癒>80", ultra[0].HealAmount > 80);

                Assert($"{cls} 究極技能MP>0",        ultra[0].MpCost > 0);
            }

            // Verify specific ultra skill properties
            var warriorUltra = SkillSystem.GetUltraSkills(PlayerClass.Warrior)[0];
            Assert("戰士究極 Effect=Burn",   warriorUltra.Effect == SkillEffect.Burn);
            Assert("戰士究極 EffectChance>0.5", warriorUltra.EffectChance > 0.5f);

            var mageUltra = SkillSystem.GetUltraSkills(PlayerClass.Mage)[0];
            Assert("法師究極 Effect=Stun",   mageUltra.Effect == SkillEffect.Stun);

            var assassinUltra = SkillSystem.GetUltraSkills(PlayerClass.Assassin)[0];
            Assert("刺客究極 Effect=Critical", assassinUltra.Effect == SkillEffect.Critical);
            Assert("刺客究極 EffectChance=0.8", Math.Abs(assassinUltra.EffectChance - 0.80f) < 0.01f);

            var paladinUltra = SkillSystem.GetUltraSkills(PlayerClass.Paladin)[0];
            Assert("聖騎士究極 IsHeal=true",  paladinUltra.IsHeal);
            Assert("聖騎士究極 Heal=100",     paladinUltra.HealAmount == 100);

            var rangerUltra = SkillSystem.GetUltraSkills(PlayerClass.Ranger)[0];
            Assert("遊俠究極 Effect=Burn",    rangerUltra.Effect == SkillEffect.Burn);
            Assert("遊俠究極 EffectChance=0.7", Math.Abs(rangerUltra.EffectChance - 0.70f) < 0.01f);

            Console.WriteLine();
        }

        // ── IsUltra Flag Tests ────────────────────────────────────────────

        private static void TestSkillIsUltraFlag()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  [IsUltra旗標測試]");
            Console.ResetColor();

            // Starter and advanced skills should NOT be ultra
            foreach (var cls in new[] { PlayerClass.Warrior, PlayerClass.Mage, PlayerClass.Assassin,
                                        PlayerClass.Paladin, PlayerClass.Ranger })
            {
                foreach (var sk in SkillSystem.GetStarterSkills(cls))
                    Assert($"{cls} 初始技能IsUltra=false ({sk.Name})", !sk.IsUltra);

                foreach (var sk in SkillSystem.GetAdvancedSkills(cls))
                    Assert($"{cls} 進階技能IsUltra=false ({sk.Name})", !sk.IsUltra);

                foreach (var sk in SkillSystem.GetUltraSkills(cls))
                    Assert($"{cls} 究極技能IsUltra=true ({sk.Name})", sk.IsUltra);
            }

            Console.WriteLine();
        }

        // ── GameConstants Tests ───────────────────────────────────────────

        private static void TestGameConstants()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  [GameConstants 測試]");
            Console.ResetColor();

            Assert("MaxRage=100",           GameConstants.MaxRage == 100);
            Assert("BerserkDuration=4",     GameConstants.BerserkDuration == 4);
            Assert("BerserkMultiplier=1.5", Math.Abs(GameConstants.BerserkMultiplier - 1.5) < 0.001);
            Assert("DefaultBurnDamage=9",   GameConstants.DefaultBurnDamage == 9);
            Assert("DefaultBurnTurns=3",    GameConstants.DefaultBurnTurns == 3);
            Assert("AdvancedSkillLevel=3",  GameConstants.AdvancedSkillLevel == 3);
            Assert("UltraSkillLevel=5",     GameConstants.UltraSkillLevel == 5);
            Assert("HPGainPerLevel=20",     GameConstants.HPGainPerLevel == 20);
            Assert("EXPScaleRate=1.6",      Math.Abs(GameConstants.EXPScaleRate - 1.6) < 0.001);

            Console.WriteLine();
        }

        // ── Helpers ───────────────────────────────────────────────────────

        private static void Assert(string testName, bool condition)
        {
            if (condition)
            {
                _passed++;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"    ✔ {testName}");
            }
            else
            {
                _failed++;
                _failures.Add(testName);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"    ✘ {testName}");
            }
            Console.ResetColor();
        }

        private static void PrintSummary()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ══════════════════════════════════════════════");
            Console.WriteLine($"  測試結果：{_passed + _failed} 項   通過 {_passed}   失敗 {_failed}");
            Console.WriteLine("  ══════════════════════════════════════════════");

            if (_failures.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  失敗項目：");
                foreach (var f in _failures)
                    Console.WriteLine($"    • {f}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n  所有測試通過！遊戲內容正確。");
            }

            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
