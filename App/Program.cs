using System;
using RPGGame.Presentation;
using RPGGame.Tests;

namespace RPGGame.App
{
    class Program
    {
        static int Main(string[] args)
        {
            // Console configuration
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            if (!Console.IsOutputRedirected)
                Console.Title = "暴走：黑暗年代記  |  RAGE: Chronicles of Darkness";

            try
            {
                if (OperatingSystem.IsWindows() && Console.WindowWidth < 70)
                    Console.WindowWidth = 70;
            }
            catch { /* Ignore if terminal doesn't support resizing */ }

            if (args.Length > 0 && args[0] == "--test")
                return GameTests.RunAll() ? 0 : 1;

            if (args.Length > 0 && args[0] == "--stress")
                return StressTests.RunAll() ? 0 : 1;

            try
            {
                new GameManager().Run();

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\n  感謝遊玩。按任意鍵退出...");
                Console.ResetColor();
                Terminal.ReadKey();
            }
            catch (InputClosedException)
            {
                Console.ResetColor();
            }
            return 0;
        }
    }
}
