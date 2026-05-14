namespace DocumentContextExtractor;

public static class CliRunner
{
    public static int Run(string[] args)
    {
        try
        {
            var values = ParseArgs(args);
            if (values.ContainsKey("help") || !values.ContainsKey("input") || !values.ContainsKey("keyword") || !values.ContainsKey("output"))
            {
                PrintUsage();
                return values.ContainsKey("help") ? 0 : 2;
            }

            var minWords = ParseInt(values, "min", 5);
            var maxWords = ParseInt(values, "max", 150);
            var options = new ExtractionOptions(
                values["keyword"],
                ParseBool(values, "smart", true),
                minWords,
                maxWords,
                values.ContainsKey("ignore-length"),
                values.ContainsKey("case-sensitive"));

            var paragraphs = DocumentReader.ReadParagraphs(values["input"]);
            var result = ExtractionEngine.Extract(paragraphs, options);
            Exporter.Export(result, values["output"]);
            Console.WriteLine($"Saved {result.Count} match(es) to {values["output"]}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }

    private static Dictionary<string, string> ParseArgs(string[] args)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (!arg.StartsWith("--", StringComparison.Ordinal))
            {
                continue;
            }

            var key = arg[2..];
            if (key is "case-sensitive" or "ignore-length" or "help")
            {
                values[key] = "true";
                continue;
            }

            if (i + 1 >= args.Length)
            {
                throw new ArgumentException($"Missing value for --{key}.");
            }

            values[key] = args[++i];
        }

        return values;
    }

    private static int ParseInt(Dictionary<string, string> values, string key, int fallback)
    {
        if (!values.TryGetValue(key, out var value))
        {
            return fallback;
        }

        return int.TryParse(value, out var parsed)
            ? parsed
            : throw new ArgumentException($"--{key} must be a number.");
    }

    private static bool ParseBool(Dictionary<string, string> values, string key, bool fallback)
    {
        if (!values.TryGetValue(key, out var value))
        {
            return fallback;
        }

        return bool.TryParse(value, out var parsed)
            ? parsed
            : throw new ArgumentException($"--{key} must be true or false.");
    }

    private static void PrintUsage()
    {
        Console.WriteLine("""
            DocumentContextExtractor.exe --input SOURCE --keyword REGEX --output OUTPUT

            Options:
              --smart true|false       Default: true
              --min NUMBER             Default: 5
              --max NUMBER             Default: 150
              --ignore-length
              --case-sensitive

            Supported input:  .docx, .md, .markdown, .txt, .html, .htm, .rtf
            Supported output: .docx, .md, .txt
            """);
    }
}
