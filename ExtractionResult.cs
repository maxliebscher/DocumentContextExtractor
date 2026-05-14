namespace DocumentContextExtractor;

public sealed record ExtractionResult(string FileNameBase, IReadOnlyList<string> Blocks)
{
    public int Count => Blocks.Count;
}
