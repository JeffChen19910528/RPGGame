using System.Collections.Generic;
using System;
using RPGGame.Domain;

namespace RPGGame.Presentation
{
    public static class AsciiArt
    {
        // All enemy art: 7 lines tall, 22 chars wide (padded)
        // All player art: 7 lines tall, 16 chars wide (padded)

        // ── PLAYER ──────────────────────────────────────────────────────────

        public static readonly string[] PlayerNormal =
        {
            "                ",
            "     .O.        ",
            "    /|=|\\       ",
            "   +-+.+-+      ",
            "     |          ",
            "    / \\         ",
            "                ",
        };

        public static readonly string[] PlayerAttack =
        {
            "                ",
            "     .O.        ",
            "    /|=|\\──>    ",
            "   +-+.+-+      ",
            "     |          ",
            "    / \\         ",
            "                ",
        };

        public static readonly string[] PlayerSkill =
        {
            "   * . * . *    ",
            "   .  .O.  .    ",
            "  *  /|=|\\  *   ",
            "  . +-+.+-+ .   ",
            "   *   |   *    ",
            "      / \\       ",
            "   * . * . *    ",
        };

        public static readonly string[] PlayerBerserk =
        {
            "  * *(.@.)* *   ",
            "  * /|=|\\  *   ",
            "  *+-+.+-+*     ",
            " ***  |  ***    ",
            "  *  / \\  *     ",
            "  * * * * *     ",
            "                ",
        };

        public static readonly string[] PlayerDefend =
        {
            "                ",
            "     .O.        ",
            "   [/|=|\\]      ",
            "  [+-+.+-+]     ",
            "    [ | ]       ",
            "    / \\         ",
            "                ",
        };

        public static readonly string[] PlayerHurt =
        {
            "    * *         ",
            "    x.O.x       ",
            "    /|=|\\       ",
            "   +-+.+-+      ",
            "     |          ",
            "    / \\         ",
            "                ",
        };

        public static readonly string[] PlayerDead =
        {
            "                ",
            "                ",
            "   _.-O-._      ",
            "  /=======\\     ",
            " ~~~~~~~~~~~    ",
            "                ",
            "                ",
        };

        // ── SLIME (22 wide) ──────────────────────────────────────────────────

        public static readonly string[] SlimeNormal =
        {
            "                      ",
            "      .~~~~~.         ",
            "     (  o o  )        ",
            "     (   v   )        ",
            "      '~~~~~'         ",
            "       '~~~'          ",
            "                      ",
        };

        public static readonly string[] SlimeHurt =
        {
            "     * * * *          ",
            "      .~~~~~.         ",
            "     (  x x  )        ",
            "     (   -   )        ",
            "      '~~~~~'         ",
            "      '~~~~~'         ",
            "                      ",
        };

        public static readonly string[] SlimeDead =
        {
            "                      ",
            "      .~~~~~.         ",
            "     (  - -  )        ",
            "     (   .   )        ",
            "      .~~~~~.         ",
            "         *            ",
            "                      ",
        };

        // ── GOBLIN KNIGHT (22 wide) ───────────────────────────────────────────

        public static readonly string[] GoblinNormal =
        {
            "      /^^^\\           ",
            "     | > < |          ",
            "     | --- |          ",
            "   /-|  +  |-\\        ",
            "     |  |  |          ",
            "     /  |  \\          ",
            "    /   |   \\         ",
        };

        public static readonly string[] GoblinAttack =
        {
            "      /^^^\\           ",
            "     | > < |          ",
            "     | --- |          ",
            "  <--| (+) |          ",
            "     |  |  |          ",
            "     /  |  \\          ",
            "    /   |   \\         ",
        };

        public static readonly string[] GoblinHurt =
        {
            "    * /^^^\\*          ",
            "     | x x |          ",
            "     | --- |          ",
            "   /-|  +  |-\\        ",
            "     |  |  |          ",
            "     /  |  \\          ",
            "    /   |   \\         ",
        };

        public static readonly string[] GoblinDead =
        {
            "                      ",
            "    ___/^^^\\__        ",
            "   / | x x | \\       ",
            "  /  | --- |  \\      ",
            " /~~~+~~+~~+~~~\\      ",
            " ~~~~~~~~~~~~~~~      ",
            "                      ",
        };

        // ── SHADOW WRAITH (22 wide) ───────────────────────────────────────────

        public static readonly string[] WraithNormal =
        {
            "    ~~~~*~~~~         ",
            "   / O     O \\        ",
            "  /  \\  v  /  \\       ",
            "  \\   ~~~~~   /       ",
            "   ~~~~~~~~~~~        ",
            "    ~~ ~~~ ~~         ",
            "     ~     ~          ",
        };

        public static readonly string[] WraithAttack =
        {
            "    ~~~~*~~~~         ",
            "  </ O     O \\        ",
            "  /  \\  ^  /  \\       ",
            "  \\   ~~~~~   /       ",
            "   ~~~~~~~~~~~        ",
            "    ~~ ~~~ ~~         ",
            "     ~     ~          ",
        };

        public static readonly string[] WraithHurt =
        {
            "   * ~~~~*~~~~ *      ",
            "   / x     x \\        ",
            "  /  \\  -  /  \\       ",
            "  \\   ~~~~~   /       ",
            "   ~~~~~~~~~~~        ",
            "    ~~ ~~~ ~~         ",
            "     ~     ~          ",
        };

        public static readonly string[] WraithDead =
        {
            "                      ",
            "    ....~....         ",
            "   .  -     -  .      ",
            "  .    .....    .     ",
            "   .............      ",
            "    .. ... ..         ",
            "                      ",
        };

        // ── DARK PALADIN (22 wide) ────────────────────────────────────────────

        public static readonly string[] PaladinNormal =
        {
            "     [=^=]            ",
            "     |> <|            ",
            "     [===]            ",
            "    /| + |\\           ",
            "   / [===] \\          ",
            "     / | \\            ",
            "    /  |  \\           ",
        };

        public static readonly string[] PaladinAttack =
        {
            "     [=^=]            ",
            "     |> <|            ",
            "     [===]            ",
            " <--/| (+)|\\          ",
            "   / [===] \\          ",
            "     / | \\            ",
            "    /  |  \\           ",
        };

        public static readonly string[] PaladinHurt =
        {
            "   * [=^=] *          ",
            "     |x  x|           ",
            "     [===]            ",
            "    /| - |\\           ",
            "   / [===] \\          ",
            "     / | \\            ",
            "    /  |  \\           ",
        };

        public static readonly string[] PaladinDead =
        {
            "                      ",
            "   ____[=^=]____      ",
            "  / -- |x  x| --\\     ",
            " /  -- [===] --  \\    ",
            "/~~~~/|  -  |\\~~~~\\   ",
            " ~~~~~~~~~~~~~~~~~~~~  ",
            "                      ",
        };

        // ── DEMON KING (22 wide) ──────────────────────────────────────────────

        public static readonly string[] DemonKingNormal =
        {
            "  Y  [=^=]  Y         ",
            "     |@ @|            ",
            "     | V |            ",
            "    [=====]           ",
            "   /|     |\\          ",
            "  / [=====] \\         ",
            "    /     \\           ",
        };

        public static readonly string[] DemonKingAttack =
        {
            "  Y  [=^=]  Y         ",
            "     |@ @|            ",
            "     | V |            ",
            " <--[=====]           ",
            "   /|     |\\          ",
            "  / [=====] \\         ",
            "    /     \\           ",
        };

        public static readonly string[] DemonKingHurt =
        {
            "* Y  [=^=]  Y *       ",
            "     |x  x|           ",
            "     | - |            ",
            "    [=====]           ",
            "   /|     |\\          ",
            "  / [=====] \\         ",
            "    /     \\           ",
        };

        public static readonly string[] DemonKingDead =
        {
            "                      ",
            "  Y__..[=^=]..__ Y    ",
            "      |x  x|          ",
            "      | - |           ",
            "   __[=====]__        ",
            " ~~~~~~~~~~~~~~~~~    ",
            "  ~~~~~~~~~~~~~~~     ",
        };

        // ── SERPENT KING (22 wide) ───────────────────────────────────────────

        public static readonly string[] SerpentNormal =
        {
            "   ~*[=III=]*~        ",
            "  / (o     o) \\      ",
            "  \\ ( ~v~~~ ) /      ",
            "   )~~~~~~~~~~(       ",
            "  (~~~~~~~~~~~~)      ",
            "  ~~~~~~~~~~~~~~~~~   ",
            "     ~~~   ~~~        ",
        };

        public static readonly string[] SerpentAttack =
        {
            "   ~*[=III=]*~        ",
            "<-/ (o     o) \\      ",
            "  \\ ( ~v~~~ ) /      ",
            "   )~~~~~~~~~~(       ",
            "  (~~~~~~~~~~~~)      ",
            "  ~~~~~~~~~~~~~~~~~   ",
            "     ~~~   ~~~        ",
        };

        public static readonly string[] SerpentHurt =
        {
            "  *~*[=III=]*~*       ",
            "  / (x     x) \\      ",
            "  \\ ( -~-~- ) /      ",
            "   )~~~~~~~~~~(       ",
            "  (~~~~~~~~~~~~)      ",
            "  ~~~~~~~~~~~~~~~~~   ",
            "     ~~~   ~~~        ",
        };

        public static readonly string[] SerpentDead =
        {
            "                      ",
            "  __~*[=III=]*~__     ",
            "  / (-.    .-) \\     ",
            "  ~~~~~~~~~~~~~~~~~   ",
            "  ~~~~~~~~~~~~~~~~~   ",
            "  ~~~  ~~~~~  ~~~     ",
            "                      ",
        };

        // ── ABYSS DEMON (22 wide) ────────────────────────────────────────────

        public static readonly string[] AbyssDemonNormal =
        {
            " \\     ~~~     /      ",
            "  \\Y (o   o) Y/      ",
            "  (  | >-< |  )       ",
            "  \\  |=====|  /      ",
            "  /  |=====|  \\      ",
            " /   / ||| \\   \\    ",
            "     ~~   ~~          ",
        };

        public static readonly string[] AbyssDemonAttack =
        {
            " \\     ~~~     /      ",
            "  \\Y (o   o) Y/      ",
            "<-(  | >-< |  )       ",
            "  \\  |=====|  /      ",
            "  /  |=====|  \\      ",
            " /   / ||| \\   \\    ",
            "     ~~   ~~          ",
        };

        public static readonly string[] AbyssDemonHurt =
        {
            "*\\     ~~~     /*     ",
            "  \\Y (x   x) Y/      ",
            "  (  | --- |  )       ",
            "  \\  |=====|  /      ",
            "  /  |=====|  \\      ",
            " /   / ||| \\   \\    ",
            "     ~~   ~~          ",
        };

        public static readonly string[] AbyssDemonDead =
        {
            "                      ",
            "   \\Y       Y/        ",
            "    ( -   - )         ",
            "  ~~~|=====|~~~       ",
            "  ~~~~~~~~~~~~~       ",
            "  ~~~~~~~~~~~~~       ",
            "                      ",
        };

        // ── PHANTOM KNIGHT (22 wide) ─────────────────────────────────────────

        public static readonly string[] PhantomNormal =
        {
            "   ~~[=^=]~~          ",
            "   ~ |> <| ~          ",
            "   ~ [===] ~          ",
            "  ~~/|   |\\~~        ",
            "  ~/       \\~        ",
            "  ~/   |   \\~        ",
            "  ~~   |   ~~         ",
        };

        public static readonly string[] PhantomAttack =
        {
            "   ~~[=^=]~~          ",
            "   ~ |> <| ~          ",
            "   ~ [===] ~          ",
            "<-~~/|   |\\~~        ",
            "  ~/       \\~        ",
            "  ~/   |   \\~        ",
            "  ~~   |   ~~         ",
        };

        public static readonly string[] PhantomHurt =
        {
            "  *~~[=^=]~~*         ",
            "   ~ |x  x| ~         ",
            "   ~ [===] ~          ",
            "  ~~/|   |\\~~        ",
            "  ~/       \\~        ",
            "  ~/   |   \\~        ",
            "  ~~   |   ~~         ",
        };

        public static readonly string[] PhantomDead =
        {
            "                      ",
            "  ....~~[=^=]..       ",
            "  . ~ |-..-| ~.       ",
            "  . ~ [===] ~.        ",
            "  ..............      ",
            "   ............       ",
            "                      ",
        };

        // ── CORRUPTED BISHOP (22 wide) ───────────────────────────────────────

        public static readonly string[] BishopNormal =
        {
            "      /|\\             ",
            "     /[+]\\            ",
            "    / |+| \\           ",
            "   [++++++]           ",
            "   |  )  ( |          ",
            "   | /    \\|          ",
            "   |/______\\|         ",
        };

        public static readonly string[] BishopAttack =
        {
            "      /|\\             ",
            "     /[+]\\            ",
            "    / |+| \\           ",
            "<--[++++++]           ",
            "   |  )  ( |          ",
            "   | /    \\|          ",
            "   |/______\\|         ",
        };

        public static readonly string[] BishopHurt =
        {
            "    * /|\\ *           ",
            "     /[x]\\            ",
            "    / |+| \\           ",
            "   [++++++]           ",
            "   |  )  ( |          ",
            "   | /    \\|          ",
            "   |/______\\|         ",
        };

        public static readonly string[] BishopDead =
        {
            "                      ",
            "  ____/|\\____         ",
            " / -- /[x]\\ --\\      ",
            "/  --[++++++]-- \\    ",
            " ~~~~~~~~~~~~~~~~     ",
            " ~~~~~~~~~~~~~~~~     ",
            "                      ",
        };

        // ── SCENES ────────────────────────────────────────────────────────────

        public static readonly string[] SceneVillage =
        {
            "  /\\     /\\          /\\    /\\   ",
            " /  \\   /  \\   /\\   /  \\  /  \\  ",
            "/    \\_/    \\ /  \\ /    \\/    \\ ",
            "|  _ | _  _ ||  ||  _    _  _  |",
            "| |_|| |_||_||  || |_|  |_||_| |",
            "|    |         |  |              |",
            " \\______________\\|______________/",
        };

        public static readonly string[] SceneForest =
        {
            "  *   *  *    *   *   *   *  *  ",
            " ***  *** *  *** *** *** ***  ** ",
            "*****  |  **  |  *|  |  *  |  **",
            "  |    |   |  |  ||  |   |  |   ",
            "  |    |   |  |  ||  |   |  |   ",
            "~~|~~~~|~~~|~~|~~||~~|~~~|~~|~~~",
            "~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~",
        };

        public static readonly string[] SceneCastle =
        {
            "    ||  ||    ||  ||    ||  ||  ",
            "   [||][||]  [||][||]  [||][||] ",
            "╔══╩══╩══╩════╩══╩══╩════╩══╩══╗",
            "║                              ║",
            "║   ╔══════╗      ╔══════╗    ║",
            "║   ║ >  < ║      ║ >  < ║    ║",
            "╚═══╩══════╩══════╩══════╩════╝",
        };

        public static readonly string[] SceneBattleflash =
        {
            " * * * * * * * * * * * * * * * ",
            "* BATTLE START! BATTLE START! * ",
            " * * * * * * * * * * * * * * * ",
        };

        // ── EFFECTS ────────────────────────────────────────────────────────

        public static readonly string[] EffectSlash =
        {
            "   ~~~~~~~~~~~~~~>  ",
        };

        public static readonly string[] EffectSlashBerserk =
        {
            " *~~~~~~~~~~~~~~>*  ",
            "  *~~~~~~~~~~~>* *  ",
        };

        public static readonly string[] EffectFire =
        {
            "  )  )  )  ) )      ",
            " ( ) ( ) ( )(       ",
            "  )  )  )  ) )      ",
        };

        public static readonly string[] EffectIce =
        {
            "  * . * . * . *     ",
            " . * . * . * . *    ",
            "  * . * . * . *     ",
        };

        public static readonly string[] EffectHeal =
        {
            "  + . + . + . +     ",
            "   + . + . + .      ",
            "  + . + . + . +     ",
        };

        public static readonly string[] EffectBerserkOn =
        {
            " *#*#*#*#*#*#*#*#*  ",
            "#*    BERSERK    *#  ",
            " *#*#*#*#*#*#*#*#*  ",
        };

        public static readonly string[] EffectHit =
        {
            "    * WHAM! *       ",
        };

        public static readonly string[] EffectCritical =
        {
            "  ** CRITICAL!! **  ",
        };

        public static readonly string[] EffectSpecialHit =
        {
            "  !! SPECIAL !!     ",
        };

        public static readonly string[] EffectLightning =
        {
            "  /\\/\\/\\/\\/\\  ",
            " /\\/\\/\\/\\/\\/ ",
            "  /\\/\\/\\/\\/\\  ",
        };

        public static readonly string[] EffectUltra =
        {
            " ★★★★★★★★★★★★★★★ ",
            " ★   U L T R A !  ★ ",
            " ★★★★★★★★★★★★★★★ ",
        };

        public static readonly string[] SceneGraveyard =
        {
            "  +    +   +    +   +  ",
            " /|\\  /|\\  /|\\  /|\\ /|\\ ",
            "  |    |    |    |   |  ",
            "__|____|____|____|___|__",
            "  .~.   .~.  .~.  .~.  ",
            " (   ) (   )(   )(   ) ",
            "  `~`   `~`  `~`  `~`  ",
        };

        // ── HELPERS ───────────────────────────────────────────────────────────

        private sealed record EnemyArtSet(string[] Normal, string[] Hurt, string[] Dead, string[] Attack);

        // Built on first use so it never depends on static field declaration order.
        private static Dictionary<EnemyKind, EnemyArtSet>? _enemyArt;

        private static Dictionary<EnemyKind, EnemyArtSet> EnemyArt => _enemyArt ??= new()
        {
            [EnemyKind.Slime] = new(SlimeNormal, SlimeHurt, SlimeDead, SlimeHurt),
            [EnemyKind.GoblinKnight] = new(GoblinNormal, GoblinHurt, GoblinDead, GoblinAttack),
            [EnemyKind.ShadowWraith] = new(WraithNormal, WraithHurt, WraithDead, WraithAttack),
            [EnemyKind.DarkPaladin] = new(PaladinNormal, PaladinHurt, PaladinDead, PaladinAttack),
            [EnemyKind.DemonKing] = new(DemonKingNormal, DemonKingHurt, DemonKingDead, DemonKingAttack),
            [EnemyKind.SerpentKing] = new(SerpentNormal, SerpentHurt, SerpentDead, SerpentAttack),
            [EnemyKind.AbyssDemon] = new(AbyssDemonNormal, AbyssDemonHurt, AbyssDemonDead, AbyssDemonAttack),
            [EnemyKind.PhantomKnight] = new(PhantomNormal, PhantomHurt, PhantomDead, PhantomAttack),
            [EnemyKind.CorruptedBishop] = new(BishopNormal, BishopHurt, BishopDead, BishopAttack),
        };

        /// <summary>Enemies without dedicated art get a name placeholder.</summary>
        public static string[] GetEnemyArt(Enemy enemy, string state = "normal")
        {
            if (!EnemyArt.TryGetValue(enemy.Kind, out var set))
                return new[] { $"  [ {enemy.Name} ]  " };

            return state switch
            {
                "hurt"   => set.Hurt,
                "dead"   => set.Dead,
                "attack" => set.Attack,
                _        => set.Normal,
            };
        }

        public static string[] GetPlayerArt(Player player, string state = "normal")
        {
            if (player.IsBerserk && state is "normal" or "attack")
                return PlayerBerserk;

            return state switch
            {
                "attack"  => PlayerAttack,
                "skill"   => PlayerSkill,
                "defend"  => PlayerDefend,
                "hurt"    => PlayerHurt,
                "dead"    => PlayerDead,
                "berserk" => PlayerBerserk,
                _         => PlayerNormal,
            };
        }
    }
}
