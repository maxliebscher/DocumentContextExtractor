namespace DocumentContextExtractor;

public sealed record ExtractionOptions(
    string Keyword,
    bool SmartFilter,
    int MinWords,
    int MaxWords,
    bool IgnoreLength,
    bool CaseSensitive);
