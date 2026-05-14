namespace DocumentContextExtractor;

public sealed record AppText
{
    public required string WindowTitle { get; init; }
    public required string Subtitle { get; init; }
    public required string SourceFile { get; init; }
    public required string SourcePlaceholder { get; init; }
    public required string Browse { get; init; }
    public required string KeywordLabel { get; init; }
    public required string KeywordPlaceholder { get; init; }
    public required string SmartContext { get; init; }
    public required string CaseSensitive { get; init; }
    public required string MinWords { get; init; }
    public required string MaxWords { get; init; }
    public required string IgnoreLength { get; init; }
    public required string ExportFormat { get; init; }
    public required string OnStopAtBlank { get; init; }
    public required string Off { get; init; }
    public required string Yes { get; init; }
    public required string No { get; init; }
    public required string Preview { get; init; }
    public required string EmptyPreview { get; init; }
    public required string ShowMore { get; init; }
    public required string ShowAll { get; init; }
    public required string HighlightMatches { get; init; }
    public required string ExtractAndSave { get; init; }
    public required string PreviewOnly { get; init; }
    public required string GitHub { get; init; }
    public required string About { get; init; }
    public required string SelectSourceFile { get; init; }
    public required string SaveExtraction { get; init; }
    public required string PreviewCount { get; init; }
    public required string Found { get; init; }
    public required string Saved { get; init; }
    public required string SaveCancelled { get; init; }
    public required string PreviewLimitReached { get; init; }
    public required string LargePreviewTitle { get; init; }
    public required string LargePreviewText { get; init; }
    public required string ExtractionFailed { get; init; }
    public required string AboutTitle { get; init; }
    public required string AboutText { get; init; }
    public required string SourceTip { get; init; }
    public required string KeywordTip { get; init; }
    public required string SmartTip { get; init; }
    public required string IgnoreLengthTip { get; init; }
    public required string MinTip { get; init; }
    public required string MaxTip { get; init; }
    public required string ShowMoreTip { get; init; }
    public required string ShowAllTip { get; init; }
    public required string HighlightMatchesTip { get; init; }
    public required string ThemeTip { get; init; }
    public required string LanguageTip { get; init; }
    public required PreviewLabels PreviewLabels { get; init; }

    public static AppText For(MainForm.UiLanguage language)
    {
        return language == MainForm.UiLanguage.German ? German : English;
    }

    private static readonly AppText German = new()
    {
        WindowTitle = "Document Context Extractor",
        Subtitle = "Findet Suchbegriffe oder Regex-Treffer in lokalen Dokumenten und exportiert saubere Kontextauszuege.",
        SourceFile = "Quelldatei",
        SourcePlaceholder = "DOCX, Markdown, TXT, HTML oder RTF hier ablegen...",
        Browse = "Durchsuchen",
        KeywordLabel = "Suchbegriff(e), Regex moeglich",
        KeywordPlaceholder = "z.B. Vertrag|Frist|Besprechung",
        SmartContext = "Smart Context",
        CaseSensitive = "Gross-/Kleinschreibung",
        MinWords = "Min. Woerter",
        MaxWords = "Max. Woerter",
        IgnoreLength = "Laengenfilter ignorieren",
        ExportFormat = "Exportformat",
        OnStopAtBlank = "An (Stop bei Leerzeile/#)",
        Off = "Aus",
        Yes = "Ja",
        No = "Nein",
        Preview = "Vorschau",
        EmptyPreview = "Datei auswaehlen, Suchbegriff eingeben und dann Vorschau oder Export starten.",
        ShowMore = "Mehr Treffer",
        ShowAll = "Alle Treffer",
        HighlightMatches = "Treffer hervorheben",
        ExtractAndSave = "Extrahieren und speichern",
        PreviewOnly = "Vorschau anzeigen",
        GitHub = "GitHub",
        About = "Info",
        SelectSourceFile = "Quelldatei auswaehlen",
        SaveExtraction = "Extraktion speichern",
        PreviewCount = "Vorschau: {0} von {1} Treffern",
        Found = "{0} Treffer gefunden.",
        Saved = "{0} Treffer gespeichert in {1}.",
        SaveCancelled = "{0} Treffer gefunden. Speichern abgebrochen.",
        PreviewLimitReached = "Vorschau hat das Sicherheitslimit erreicht. Der Export enthaelt trotzdem alle Treffer.",
        LargePreviewTitle = "Grosse Vorschau",
        LargePreviewText = "Diese Vorschau ist sehr gross. Der Export enthaelt bereits alle Treffer. Soll die Vorschau bis zum Sicherheitslimit erweitert werden?",
        ExtractionFailed = "Extraktion fehlgeschlagen",
        AboutTitle = "Info",
        AboutText = "Document Context Extractor\n\nLokale Windows-App fuer DOCX, Markdown, TXT, HTML und RTF.\n\nKeine Cloud-Uploads, keine Telemetrie, keine Nutzerkonten. Dateien bleiben lokal auf diesem Rechner.\n\nLizenz: MIT",
        SourceTip = "Waehle eine lokale Datei oder lege sie per Drag-and-drop ab.",
        KeywordTip = "Normale Begriffe funktionieren direkt. Regex ist ebenfalls moeglich, z.B. Vertrag|Frist.",
        SmartTip = "Erweitert Treffer nach oben und unten bis zur naechsten Leerzeile oder # Ueberschrift.",
        IgnoreLengthTip = "Wenn aktiv, werden Min.- und Max.-Woerter ignoriert. Der Kontext laeuft dann nur bis Leerzeile oder # Ueberschrift.",
        MinTip = "Sehr kurze Abschnitte oberhalb eines Treffers koennen uebersprungen werden.",
        MaxTip = "Sehr lange Abschnitte unterhalb eines Treffers koennen die Kontext-Erweiterung stoppen.",
        ShowMoreTip = "Laedt weitere Treffer in die Vorschau. Der Export ist davon nicht begrenzt.",
        ShowAllTip = "Zeigt alle Treffer, solange die Vorschau das Sicherheitslimit nicht erreicht.",
        HighlightMatchesTip = "Markiert die gefundenen Suchtreffer nur in der Vorschau. Der Export bleibt unveraendert.",
        ThemeTip = "Farbschema der Oberflaeche.",
        LanguageTip = "Sprache der Oberflaeche.",
        PreviewLabels = PreviewLabels.German
    };

    private static readonly AppText English = new()
    {
        WindowTitle = "Document Context Extractor",
        Subtitle = "Find keyword or regex matches in local documents and export clean context excerpts.",
        SourceFile = "Source file",
        SourcePlaceholder = "Drop a DOCX, Markdown, TXT, HTML, or RTF file here...",
        Browse = "Browse",
        KeywordLabel = "Keyword(s), regex supported",
        KeywordPlaceholder = "e.g. contract|deadline|meeting",
        SmartContext = "Smart context",
        CaseSensitive = "Case sensitive",
        MinWords = "Min words",
        MaxWords = "Max words",
        IgnoreLength = "Ignore length",
        ExportFormat = "Export format",
        OnStopAtBlank = "On (stop at blank/#)",
        Off = "Off",
        Yes = "Yes",
        No = "No",
        Preview = "Preview",
        EmptyPreview = "Choose a file, enter a keyword, then preview or export.",
        ShowMore = "More matches",
        ShowAll = "All matches",
        HighlightMatches = "Highlight matches",
        ExtractAndSave = "Extract and save",
        PreviewOnly = "Show preview",
        GitHub = "GitHub",
        About = "About",
        SelectSourceFile = "Select source file",
        SaveExtraction = "Save extraction",
        PreviewCount = "Preview: {0} of {1} matches",
        Found = "Found {0} match(es).",
        Saved = "Saved {0} match(es) to {1}.",
        SaveCancelled = "Found {0} match(es). Save cancelled.",
        PreviewLimitReached = "Preview reached the safety limit. Export still includes all matches.",
        LargePreviewTitle = "Large preview",
        LargePreviewText = "This is a very large preview. The export already includes every match. Show as much as the safety limit allows?",
        ExtractionFailed = "Extraction failed",
        AboutTitle = "About",
        AboutText = "Document Context Extractor\n\nLocal Windows app for DOCX, Markdown, TXT, HTML, and RTF.\n\nNo cloud uploads, no telemetry, no user accounts. Files stay local on this computer.\n\nLicense: MIT",
        SourceTip = "Choose a local file or drop it into the window.",
        KeywordTip = "Plain keywords work directly. Regex is supported, e.g. contract|deadline.",
        SmartTip = "Expands matches upward and downward until the next blank line or # heading.",
        IgnoreLengthTip = "When enabled, min/max word limits are ignored. Context then only stops at blank lines or # headings.",
        MinTip = "Very short paragraphs above a match can be skipped.",
        MaxTip = "Very long paragraphs below a match can stop context expansion.",
        ShowMoreTip = "Loads more matches into the preview. Export is not preview-limited.",
        ShowAllTip = "Shows all matches unless the preview safety limit is reached.",
        HighlightMatchesTip = "Highlights found search matches in the preview only. Export output stays unchanged.",
        ThemeTip = "Interface color theme.",
        LanguageTip = "Interface language.",
        PreviewLabels = PreviewLabels.English
    };
}
