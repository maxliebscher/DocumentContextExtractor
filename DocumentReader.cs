using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace DocumentContextExtractor;

public static class DocumentReader
{
    public static IReadOnlyList<string> ReadParagraphs(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Select a source file.");
        }

        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Source file was not found.", path);
        }

        var extension = Path.GetExtension(path).ToLowerInvariant();
        return extension switch
        {
            ".docx" => ReadDocx(path),
            ".txt" or ".md" or ".markdown" => File.ReadAllLines(path),
            ".html" or ".htm" => ReadHtml(path),
            ".rtf" => ReadRtf(path),
            _ => throw new NotSupportedException($"Unsupported input format: {extension}")
        };
    }

    private static IReadOnlyList<string> ReadDocx(string path)
    {
        using var archive = ZipFile.OpenRead(path);
        var entry = archive.GetEntry("word/document.xml")
            ?? throw new InvalidDataException("This DOCX does not contain word/document.xml.");

        using var stream = entry.Open();
        var document = XDocument.Load(stream);
        var w = XNamespace.Get("http://schemas.openxmlformats.org/wordprocessingml/2006/main");
        var paragraphs = new List<string>();

        foreach (var paragraph in document.Descendants(w + "p"))
        {
            var builder = new StringBuilder();
            foreach (var element in paragraph.Descendants())
            {
                if (element.Name == w + "t")
                {
                    builder.Append(element.Value);
                }
                else if (element.Name == w + "tab")
                {
                    builder.Append('\t');
                }
                else if (element.Name == w + "br")
                {
                    builder.AppendLine();
                }
            }

            paragraphs.Add(builder.ToString());
        }

        return paragraphs;
    }

    private static IReadOnlyList<string> ReadHtml(string path)
    {
        var html = File.ReadAllText(path);
        html = Regex.Replace(html, @"<(script|style)\b[^>]*>.*?</\1>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
        html = Regex.Replace(html, @"<(p|div|section|article|h[1-6]|li|br)\b[^>]*>", "\n", RegexOptions.IgnoreCase);
        html = Regex.Replace(html, @"</(p|div|section|article|h[1-6]|li)>", "\n", RegexOptions.IgnoreCase);
        html = Regex.Replace(html, "<[^>]+>", " ");

        var text = WebUtility.HtmlDecode(html);
        return SplitUsefulLines(text);
    }

    private static IReadOnlyList<string> ReadRtf(string path)
    {
        var rtf = File.ReadAllText(path);
        var text = RtfToPlainText(rtf);
        return SplitUsefulLines(text);
    }

    private static IReadOnlyList<string> SplitUsefulLines(string text)
    {
        return text
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n')
            .Select(line => Regex.Replace(line, @"[ \t]+", " ").Trim())
            .ToArray();
    }

    private static string RtfToPlainText(string rtf)
    {
        var result = new StringBuilder();
        var ignorableDestinationDepth = -1;
        var depth = 0;

        for (var i = 0; i < rtf.Length; i++)
        {
            var ch = rtf[i];
            switch (ch)
            {
                case '{':
                    depth++;
                    break;
                case '}':
                    if (depth == ignorableDestinationDepth)
                    {
                        ignorableDestinationDepth = -1;
                    }
                    depth = Math.Max(0, depth - 1);
                    break;
                case '\\':
                    i = ReadRtfControl(rtf, i, result, depth, ref ignorableDestinationDepth);
                    break;
                default:
                    if (ignorableDestinationDepth == -1 && ch != '\0')
                    {
                        result.Append(ch);
                    }

                    break;
            }
        }

        return result.ToString();
    }

    private static int ReadRtfControl(
        string rtf,
        int slashIndex,
        StringBuilder result,
        int depth,
        ref int ignorableDestinationDepth)
    {
        if (slashIndex + 1 >= rtf.Length)
        {
            return slashIndex;
        }

        var next = rtf[slashIndex + 1];
        if (next is '\\' or '{' or '}')
        {
            if (ignorableDestinationDepth == -1)
            {
                result.Append(next);
            }

            return slashIndex + 1;
        }

        if (next == '*')
        {
            if (ignorableDestinationDepth == -1)
            {
                ignorableDestinationDepth = depth;
            }

            return slashIndex + 1;
        }

        if (next == '~')
        {
            if (ignorableDestinationDepth == -1)
            {
                result.Append('\u00A0');
            }

            return slashIndex + 1;
        }

        if (next == '_')
        {
            if (ignorableDestinationDepth == -1)
            {
                result.Append('-');
            }

            return slashIndex + 1;
        }

        if (next is '\r' or '\n')
        {
            if (ignorableDestinationDepth == -1)
            {
                result.AppendLine();
            }

            return slashIndex + 1;
        }

        if (next == '\'')
        {
            if (slashIndex + 3 < rtf.Length &&
                byte.TryParse(rtf.Substring(slashIndex + 2, 2), System.Globalization.NumberStyles.HexNumber, null, out var value) &&
                ignorableDestinationDepth == -1)
            {
                result.Append((char)value);
            }

            return Math.Min(slashIndex + 3, rtf.Length - 1);
        }

        if (!char.IsLetter(next))
        {
            return slashIndex + 1;
        }

        var index = slashIndex + 1;
        var wordStart = index;
        while (index < rtf.Length && char.IsLetter(rtf[index]))
        {
            index++;
        }

        var word = rtf[wordStart..index];
        var sign = 1;
        if (index < rtf.Length && rtf[index] == '-')
        {
            sign = -1;
            index++;
        }

        var numberStart = index;
        while (index < rtf.Length && char.IsDigit(rtf[index]))
        {
            index++;
        }

        int? parameter = null;
        if (numberStart != index && int.TryParse(rtf[numberStart..index], out var parsed))
        {
            parameter = parsed * sign;
        }

        if (ignorableDestinationDepth == -1)
        {
            AppendRtfControlText(word, parameter, result);
        }

        if (index < rtf.Length && rtf[index] == ' ')
        {
            return index;
        }

        return index - 1;
    }

    private static void AppendRtfControlText(string word, int? parameter, StringBuilder result)
    {
        switch (word)
        {
            case "par":
            case "line":
                result.AppendLine();
                break;
            case "tab":
                result.Append('\t');
                break;
            case "u" when parameter.HasValue:
                var codePoint = parameter.Value < 0 ? parameter.Value + 65536 : parameter.Value;
                if (codePoint is >= 0 and <= 0xFFFF)
                {
                    result.Append((char)codePoint);
                }
                else if (codePoint is >= 0x10000 and <= 0x10FFFF)
                {
                    result.Append(char.ConvertFromUtf32(codePoint));
                }

                break;
        }
    }
}
