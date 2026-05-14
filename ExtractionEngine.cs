using System.Text.RegularExpressions;

namespace DocumentContextExtractor;

public static class ExtractionEngine
{
    public static ExtractionResult Extract(IReadOnlyList<string> paragraphs, ExtractionOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Keyword))
        {
            throw new ArgumentException("Keyword/regex is required.");
        }

        if (options.MinWords < 0)
        {
            throw new ArgumentException("Min words must be 0 or greater.");
        }

        if (options.MaxWords < 1)
        {
            throw new ArgumentException("Max words must be 1 or greater.");
        }

        if (options.MinWords > options.MaxWords && !options.IgnoreLength)
        {
            throw new ArgumentException("Min words must be less than or equal to max words.");
        }

        Regex keywordPattern;
        try
        {
            var regexOptions = RegexOptions.CultureInvariant;
            if (!options.CaseSensitive)
            {
                regexOptions |= RegexOptions.IgnoreCase;
            }

            keywordPattern = new Regex(options.Keyword, regexOptions, TimeSpan.FromSeconds(2));
        }
        catch (ArgumentException ex)
        {
            throw new ArgumentException($"Invalid regex: {ex.Message}", ex);
        }

        var extractedBlocks = new List<string>();
        var usedIndexes = new HashSet<int>();

        for (var index = 0; index < paragraphs.Count; index++)
        {
            var text = paragraphs[index];
            if (!keywordPattern.IsMatch(text) || usedIndexes.Contains(index))
            {
                continue;
            }

            var start = Math.Max(0, index - 1);
            var end = Math.Min(paragraphs.Count - 1, index + 1);

            for (var i = start - 1; i >= 0; i--)
            {
                var txt = paragraphs[i].Trim();
                if (txt.Length == 0 || txt.StartsWith("#", StringComparison.Ordinal))
                {
                    break;
                }

                if (options.SmartFilter && !options.IgnoreLength && CountWords(txt) < options.MinWords)
                {
                    continue;
                }

                start = i;
            }

            for (var i = end + 1; i < paragraphs.Count; i++)
            {
                var txt = paragraphs[i].Trim();
                if (txt.Length == 0 || txt.StartsWith("#", StringComparison.Ordinal))
                {
                    break;
                }

                if (options.SmartFilter &&
                    !options.IgnoreLength &&
                    CountWords(txt) > options.MaxWords &&
                    !keywordPattern.IsMatch(txt))
                {
                    break;
                }

                end = i;
            }

            var blockLines = new List<string>();
            for (var i = start; i <= end; i++)
            {
                blockLines.Add(paragraphs[i]);
                usedIndexes.Add(i);
            }

            var blockText = string.Join(Environment.NewLine, blockLines).Trim();
            if (blockText.Length > 0)
            {
                extractedBlocks.Add(blockText);
            }
        }

        if (extractedBlocks.Count == 0)
        {
            throw new InvalidOperationException("No matches found.");
        }

        return new ExtractionResult(GenerateFileNameBase(options), extractedBlocks);
    }

    private static int CountWords(string text)
    {
        return Regex.Matches(text, @"\S+").Count;
    }

    private static string GenerateFileNameBase(ExtractionOptions options)
    {
        var date = DateTime.Now.ToString("yyyyMMdd");
        var keyword = SanitizeFileNamePart(options.Keyword);
        var baseName = $"Context-Extract-{keyword}";
        var filters = new List<string>();

        if (options.SmartFilter)
        {
            filters.Add("smart");
        }

        if (!options.IgnoreLength)
        {
            filters.Add($"length{options.MinWords}-{options.MaxWords}");
        }

        if (options.CaseSensitive)
        {
            filters.Add("case");
        }

        if (filters.Count > 0)
        {
            baseName += "_" + string.Join("_", filters);
        }

        return $"{baseName}_{date}";
    }

    private static string SanitizeFileNamePart(string value)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var sanitized = new string(value.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray()).Trim();
        sanitized = Regex.Replace(sanitized, @"\s+", "_");
        return sanitized.Length == 0 ? "keyword" : sanitized;
    }
}
