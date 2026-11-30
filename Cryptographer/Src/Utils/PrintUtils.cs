using Cryptographer;
using Cryptographer.Classes;
using Cryptographer.Utils;
using System.Diagnostics;
using System.Runtime.InteropServices;

internal static class PrintUtils
{
    // CLI UTILS
    private const string C_RED = "\x1b[91m";
    private const string C_GREEN = "\x1b[92m";
    private const string C_DARKYELLOW = "\x1b[33m";
    private const string C_YELLOW = "\x1b[93m";
    private const string C_GRAY = "\x1b[37m";

    private static void ClearLines(int numLines)
    {
        int currentTop = Console.CursorTop;
        int startLine = Math.Max(0, currentTop - numLines + 1);

        for (int line = currentTop; line >= startLine; line--)
        {
            Console.SetCursorPosition(0, line);
            Console.Write(new string(' ', Console.WindowWidth));
        }

        Console.SetCursorPosition(0, startLine);
    }

    /// <summary>Console.ReadKey() except it doesn't detect stuff like the Win key</summary>
    private static ConsoleKeyInfo ReadUntilValidKey()
    {
        // i hate buffer :(
        while (Console.KeyAvailable)
            Console.ReadKey(true);

        while (true)
        {
            ConsoleKeyInfo k = Console.ReadKey(true);
            if (k.KeyChar != 0)
                return k;
        }
    }

    // PRINTUTILS
    public static string GetInput(Dictionary<string, string> args)
    {
        EnableColors();

        if (args.TryGetValue("in", out string? input))
        {
            Console.WriteLine();
            if (!input.EndsWith(".txt"))
                return input;

            return File.ReadAllText($"{AppContext.BaseDirectory}/{input}");
        }

        Console.WriteLine("Input the text you want to decrypt:");
        input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Input can't be empty. Please try again.");
            return GetInput(args);
        }

        Console.WriteLine();
        return input;
    }

    public static string GetKey(Dictionary<string, string> args)
    {
        if (args.TryGetValue("key", out string? key))
        {
            Config.UseKey = true;
            return key;
        }

        if (!Config.UseKey)
            return "";

        Console.WriteLine("Input the suspected key (if you don't have any, leave blank):");
        key = Console.ReadLine();

        Console.WriteLine();
        return key ?? "";
    }

    private static bool asking = false;
    public static bool AskOutput(string str, DecryptionBranch branch)
    {
        ClearLines(1);
        asking = true;

        Console.Write($"Possible plaintext: {str} ({C_GREEN}y{C_GRAY}/{C_RED}n{C_GRAY})?");

        ConsoleKeyInfo key = ReadUntilValidKey();

        if (key.Key != ConsoleKey.Y)
        {
            int lineCount = str.Split('\n').Length;
            ClearLines(lineCount);

            asking = false;
            return false;
        }
        // then its plaintext

        if (Config.showStackTrace)
        {
            // show cipher used to get to the plaintext by backtracking up the tree
            Console.ForegroundColor = ConsoleColor.Blue;

            IDecoder branchMethod = DecoderFactory.FromId(branch.MethodId);
            List<string> methods = new() { branchMethod.Name };
            DecryptionNode node = branch.Parent;

            while (node != null && node.Method != "")
            {
                methods.Add(node.Method);
                node = node.Parent!;
            }

            Console.WriteLine("\nMethods Used:");
            for (int i = methods.Count - 1; i >= 0; i--)
                Console.WriteLine($" -{methods[i]}");
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;

        asking = false;
        return true;
    }

    [Obsolete("only for debugging")]
    public static Dictionary<string, Stopwatch> timers = new();
    [Obsolete("only for debugging")]
    public static void StartTimer(string name)
    {
        if (timers.ContainsKey(name)) { return; }

        timers.Add(name, Stopwatch.StartNew());
    }
    [Obsolete("only for debugging")]

    public static void StopTimer(string name)
    {
        if (!timers.TryGetValue(name, out Stopwatch? timer)) return;

        timer.Stop();
        timers.Remove(name);

        Console.WriteLine($"{name}: {timer.ElapsedMilliseconds}ms");
    }

    public static void DisplayWorkText(Searcher searcher)
    {
        List<char> things = new() { '|', '/', '-', '\\' };
        new Thread(() =>
        {
            int thing = 1;
            while ((int)searcher.status < 2)
            {
                Thread.Sleep(250);

                // change console name
                Console.Title = $"Cryptographer {Config.version} | {searcher.totalDecryptions} Decryptions";

                if ((int)searcher.status >= 2) break;  // < 2 means not started or searching
                if (asking) continue;

                // write Working...
                ClearLines(1);
                Console.Write($"{things[thing]} Working");
                thing = (thing + 1) % (things.Count);
            }

        }).Start();
    }

    public static void HandleSearchResult(searchStatus status)
    {
        ClearLines(1);

        if (status == searchStatus.SUCCESS)
        {
            ReadUntilValidKey();
            Console.ResetColor();
            return;
        }

        // :(
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("sorry, i wasn't able to find a meaningful decryption =(");

        ReadUntilValidKey();
        Console.ResetColor();
    }

    public static void DisplayHelpText()
    {
        Console.WriteLine("Cryptographer\n" +
            "Source: https://github.com/fosterchild1/Cryptographer\n\n" +
            "Example usage: cryptographer --in=aHR0cHM6Ly9naXRodWIuY29tL2Zvc3RlcmNoaWxkMS8 --maxdepth=2\n\n" +
            "Configuration:\n" +
            "Config Name | Default | What it does\n" +
            "h / help                Displays the help text.\n" +
            "plaintext=    float     Minimum score needed for an output to be considered plaintext, 0 = Default.\n" +
            "maxdepth=     byte      The max depth of the search, 0 = Default.\n" +
            "trigrams=     boolean   Use trigrams instead of quadgrams when determining plaintext.\n" +
            "stacktrace=   boolean   Shows the ciphers used to get to the plaintext.\n" +
            "timeout=      int       Max time the search can go on for (in seconds), 0 = Default.\n" +
            "dbg=          boolean   Shows decryptions happening in real time.\n" +
            "usekey=       boolean   Enables keyed ciphers such as Vigenère.\n"
        );

        Environment.Exit(0);
    }

    public static void PrintDbgDecryption(DecryptionBranch branch)
    {
        string text = branch.Parent.Text;
        string truncated = text.Length >= 60 ? $"{text.Substring(0, 60)}.. [truncated]" : text;

        IDecoder branchMethod = DecoderFactory.FromId(branch.MethodId);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"APPLIED: {C_DARKYELLOW}{branchMethod.Name} {C_YELLOW}| ON: {C_DARKYELLOW}{'"'}{truncated}{'"'} {C_YELLOW}| AT DEPTH: {C_DARKYELLOW}" +
            $"{branch.Parent.Depth}");

        Console.ResetColor();
    }

    // ENABLE COLORS
    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool GetConsoleMode(IntPtr hConsoleHandle, out int lpMode);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool SetConsoleMode(IntPtr hConsoleHandle, int dwMode);

    public static void EnableColors()
    {
        nint handle = GetStdHandle(-11);
        if (!GetConsoleMode(handle, out int mode)) return;

        SetConsoleMode(handle, mode | 0x0004);
    }
}
