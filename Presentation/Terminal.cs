using System;
using System.IO;
using System.Threading;

namespace RPGGame.Presentation
{
    /// <summary>Thrown when stdin is closed, so input loops can end instead of spinning forever.</summary>
    public sealed class InputClosedException : Exception
    {
        public InputClosedException() : base("Standard input was closed.") { }
    }

    /// <summary>
    /// The only gateway to console operations that can fail or block: input, clearing,
    /// cursor queries and timed delays. Keeps the game usable with redirected streams.
    /// </summary>
    public static class Terminal
    {
        /// <summary>When true, "press any key" prompts return immediately. Overridable for headless runs.</summary>
        public static bool NonInteractive { get; set; } = Console.IsInputRedirected;

        /// <summary>False in Instant text speed: transient animation frames are skipped entirely.</summary>
        public static bool AnimationsEnabled => GameSettings.SpeedFactor > 0;

        public static string ReadLine() => Console.ReadLine() ?? throw new InputClosedException();

        public static ConsoleKey ReadKey() => NonInteractive ? ConsoleKey.NoName : Console.ReadKey(true).Key;

        /// <summary>Sleeps for a duration scaled by the player's text speed setting.</summary>
        public static void Delay(int ms)
        {
            int scaled = (int)(ms * GameSettings.SpeedFactor);
            if (scaled > 0) Thread.Sleep(scaled);
        }

        public static void Clear()
        {
            if (Console.IsOutputRedirected) return;
            try { Console.Clear(); }
            catch (IOException) { /* terminal does not support clearing */ }
        }

        /// <summary>Current cursor row, or -1 when the output has no cursor.</summary>
        public static int CursorTop
        {
            get
            {
                if (Console.IsOutputRedirected) return -1;
                try { return Console.CursorTop; }
                catch (IOException) { return -1; }
            }
        }
    }
}
