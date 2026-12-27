using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace DocumentContextExtractor;

public static class Exporter
{
    private const int DefaultPreviewCharacters = 800000;

    public static void Export(ExtractionResult result, string path)
    {
        var extension = Path.GetExtension(path).ToLowerInvariant();
        switch (extension)
        {
            case ".md":
                File.WriteAllText(path, BuildMarkdown(result), Encoding.UTF8);
                break;
            case ".txt":
                File.WriteAllText(path, BuildText(result), Encoding.UTF8);
                break;
            case ".docx":
                WriteDocx(result, path);
                break;
            default:
                throw new NotSupportedException($"Unsupported export format: {extension}");
        }
    }

    public static PreviewContent BuildPreview(
        ExtractionResult result,
        int maxBlocks = 10,
        int maxCharacters = DefaultPreviewCharacters,
        PreviewLabels? labels = null)
    {
        labels ??= PreviewLabels.English;
        var builder = new StringBuilder();
        var includedBlocks = 0;
        var truncatedByCharacters = false;

        foreach (var (block, index) in result.Blocks.Take(maxBlocks).Select((block, index) => (block, index)))
        {
            if (builder.Length > maxCharacters)
            {
                truncatedByCharacters = true;
                break;
            }

            builder.AppendLine($"### {labels.Match} {index + 1}");
            builder.AppendLine();
            builder.AppendLine(block);
            builder.AppendLine();
            builder.AppendLine("---");
            builder.AppendLine();
            includedBlocks++;
        }

        if (result.Blocks.Count > includedBlocks)
        {
            builder.AppendLine(string.Format(labels.ShowsCount, includedBlocks, result.Blocks.Count));
            builder.AppendLine(truncatedByCharacters
                ? labels.SafetyLimit
                : labels.ExpandHint);
        }

        return new PreviewContent(builder.ToString(), includedBlocks, truncatedByCharacters);
    }

    private static string BuildMarkdown(ExtractionResult result)
    {
        return string.Join(Environment.NewLine, result.Blocks.Select((block, index) =>
            $"### Match {index + 1}{Environment.NewLine}{Environment.NewLine}{block}{Environment.NewLine}{Environment.NewLine}---{Environment.NewLine}"));
    }

    private static string BuildText(ExtractionResult result)
    {
        return string.Join(Environment.NewLine, result.Blocks.Select((block, index) =>
            $"Match {index + 1}{Environment.NewLine}{Environment.NewLine}{block}{Environment.NewLine}{Environment.NewLine}-----------------------------------{Environment.NewLine}"));
    }

    private static void WriteDocx(ExtractionResult result, string path)
    {
        var documentXml = DocumentXml(result);
        var directory = Path.GetDirectoryName(Path.GetFullPath(path)) ?? ".";
        Directory.CreateDirectory(directory);
        var tempPath = Path.Combine(directory, $".{Path.GetFileName(path)}.{Guid.NewGuid():N}.tmp");

        try
        {
            using (var archive = ZipFile.Open(tempPath, ZipArchiveMode.Create))
            {
                WriteEntry(archive, "[Content_Types].xml", ContentTypesXml());
                WriteEntry(archive, "_rels/.rels", PackageRelsXml());
                WriteEntry(archive, "word/document.xml", documentXml);
            }

            File.Move(tempPath, path, overwrite: true);
        }
        catch
        {
            if (File.Exists(tempPath))
            {
                try
                {
                    File.Delete(tempPath);
                }
                catch
                {
                }
            }

            throw;
        }
    }

    private static void WriteEntry(ZipArchive archive, string path, string content)
    {
        var entry = archive.CreateEntry(path, CompressionLevel.Optimal);
        using var stream = entry.Open();
        using var writer = new StreamWriter(stream, new UTF8Encoding(false));
        writer.Write(content);
    }

    private static string ContentTypesXml()
    {
        return """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
              <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
              <Default Extension="xml" ContentType="application/xml"/>
              <Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>
            </Types>
            """;
    }

    private static string PackageRelsXml()
    {
        return """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
              <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/>
            </Relationships>
            """;
    }

    private static string DocumentXml(ExtractionResult result)
    {
        var w = XNamespace.Get("http://schemas.openxmlformats.org/wordprocessingml/2006/main");
        var body = new XElement(w + "body");

        foreach (var (block, index) in result.Blocks.Select((block, index) => (block, index)))
        {
            body.Add(Paragraph(w, $"### Match {index + 1}", bold: true));
            foreach (var line in SplitBlockLines(block))
            {
                body.Add(Paragraph(w, line));
            }

            body.Add(Paragraph(w, "-----------------------------------"));
        }

        body.Add(new XElement(w + "sectPr", new XElement(w + "pgSz",
            new XAttribute(w + "w", "12240"),
            new XAttribute(w + "h", "15840"))));

        var document = new XDocument(
            new XDeclaration("1.0", "UTF-8", "yes"),
            new XElement(w + "document", new XAttribute(XNamespace.Xmlns + "w", w), body));

        return document.ToString(SaveOptions.DisableFormatting);
    }

    private static XElement Paragraph(XNamespace w, string text, bool bold = false)
    {
        var safeText = SanitizeXmlText(text);
        var runProperties = bold ? new XElement(w + "rPr", new XElement(w + "b")) : null;
        return new XElement(w + "p",
            new XElement(w + "r",
                runProperties,
                new XElement(w + "t", new XAttribute(XNamespace.Xml + "space", "preserve"), safeText)));
    }

    private static string SanitizeXmlText(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(text.Length);
        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];
            if (char.IsHighSurrogate(ch))
            {
                if (i + 1 < text.Length && XmlConvert.IsXmlSurrogatePair(text[i + 1], ch))
                {
                    builder.Append(ch);
                    builder.Append(text[i + 1]);
                    i++;
                }

                continue;
            }

            if (XmlConvert.IsXmlChar(ch))
            {
                builder.Append(ch);
            }
        }

        return builder.ToString();
    }

    private static IEnumerable<string> SplitBlockLines(string block)
    {
        return block
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n');
    }
}

public sealed record PreviewContent(string Text, int IncludedBlocks, bool TruncatedByCharacters);

public sealed record PreviewLabels(string Match, string ShowsCount, string SafetyLimit, string ExpandHint)
{
    public static readonly PreviewLabels English = new(
        "Match",
        "Preview shows {0} of {1} matches.",
        "The preview stopped at the safety limit. Export still includes all matches.",
        "Use More matches or All matches to expand the preview. Export always includes all matches.");

    public static readonly PreviewLabels German = new(
        "Treffer",
        "Vorschau zeigt {0} von {1} Treffern.",
        "Die Vorschau stoppt am Sicherheitslimit. Der Export enthaelt trotzdem alle Treffer.",
        "Mit Mehr Treffer oder Alle Treffer laesst sich die Vorschau erweitern. Der Export enthaelt immer alle Treffer.");
}
