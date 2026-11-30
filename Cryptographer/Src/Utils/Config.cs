/*
 * Holds default values for the program.
 * All boolean values must be kept false, so cli arguments have a better user experience. like i care much about that anyway.
 */
namespace Cryptographer.Utils
{
    internal static class Config
    {
        /// <summary> Self-explanatory </summary>
        public static string version = "v3.0.3";

        /// <summary> Minimum score needed for an output to be considered plaintext, 0 = Default </summary>
        public static float scorePrintThreshold = 25;

        /// <summary> Max time the search can go on for (in seconds), 0 = Default </summary>
        public static int searchTimeout = int.MaxValue;

        /// <summary> The max depth of the search, 0 = Default </summary>
        public static byte maxDepth = 30;

        /// <summary> Use trigrams instead of quadgrams when determining plaintext </summary>
        public static bool useTrigrams = false;

        /// <summary> Shows the ciphers used to get to the plaintext </summary>
        public static bool showStackTrace = false;

        /// <summary> Shows decryptions happening in real time </summary>
        public static bool debug = false;

        /// <summary> Enables keyed ciphers such as Vigenère </summary>
        public static bool UseKey = false;

        private static void TryParse<T>(Dictionary<string, string> args, string key, ref T arg)
        {
            if (!args.TryGetValue(key, out var str)) return;

            T converted = arg;
            try
            {
                converted = (T)Convert.ChangeType(str!, typeof(T));

                if (converted.Equals(default(T)) && typeof(T) != typeof(bool))
                    converted = arg;

            }
            catch { }
            arg = converted;
        }

        public static void TrySet(Dictionary<string, string> args)
        {
            if (args.Count == 0) return;

            // this is ugly
            TryParse(args, "plaintext", ref scorePrintThreshold);
            TryParse(args, "maxdepth", ref maxDepth);
            TryParse(args, "trigrams", ref useTrigrams);
            TryParse(args, "stacktrace", ref showStackTrace);
            TryParse(args, "timeout", ref searchTimeout);
            TryParse(args, "dbg", ref debug);
            TryParse(args, "usekey", ref UseKey);
        }

        private static List<string> cfgList = new() { "plaintext", "maxdepth", "trigrams", "stacktrace", "timeout", "dbg", "usekey" };
        public static void SetFromFile(string path)
        {
            IniFile file = new(path);
            if (file == null) file = new("config.ini"); // fallback
            if (file == null) return;

            Dictionary<string, string> args = new();

            foreach (string name in cfgList)
            {
                string value = file.Read(name, "Cryptographer");
                args[name] = value;
            }

            TrySet(args);
        }

        public static Dictionary<string, string> CLIargs = new();
        public static void SetFromCLI(string[] args)
        {
            Dictionary<string, string> argDict = new();
            foreach (string s in args)
            {
                string[] split = s.TrimStart('-').Split("=");
                    
                if (split[0] == "help" || split[0] == "h")
                    PrintUtils.DisplayHelpText();

                argDict.TryAdd(split[0].ToLower(), split[1]);
            }
            CLIargs = argDict;

            if (argDict.TryGetValue("cfg", out string? path)) // custom config file
                SetFromFile(path);

            TrySet(argDict); // override config with cli arguments
        }

        public static void Update(string[] args=default!)
        {
            if (args == null || args.Length == 0)
            {
                SetFromFile("config.ini");
                return;
            }

            SetFromCLI(args);
        }
    }
}
