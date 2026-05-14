# Document Context Extractor v0.1.0

Initial Windows release.

## Highlights

- Offline Windows app for extracting context blocks from local documents.
- Supports `.docx`, `.md`, `.markdown`, `.txt`, `.html`, `.htm`, and `.rtf` input.
- Exports to `.docx`, `.md`, and `.txt`.
- Regex or plain keyword search with optional case-sensitive matching.
- Smart context expansion until blank paragraphs or `#` headings.
- Preview safety limits with **More matches** and **All matches**.
- Preview-only match highlighting, enabled by default.
- German/English UI with automatic German default on German systems.
- Calm Burgundy, Dark Violet, and Soft Slate themes.
- Local-only About note: no cloud uploads, no telemetry, no user accounts.
- Burgundy Windows app icon.

## Release Asset

```powershell
dotnet publish .\DocumentContextExtractor.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:EnableCompressionInSingleFile=true
```

The Windows release ZIP contains a self-contained `DocumentContextExtractor.exe`. Users do not need the .NET SDK.

## Verification

The release build was smoke-tested with:

```powershell
DocumentContextExtractor.exe --input README.md --keyword "document|context" --output smoke-general.md
```

Result: matches exported successfully.
