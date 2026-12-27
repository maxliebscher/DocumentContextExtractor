namespace DocumentContextExtractor;

using System.Diagnostics;
using System.Globalization;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;

public sealed class MainForm : Form
{
    private const int DefaultPreviewLimit = 10;
    private const int PreviewStep = 25;
    private const string RepositoryUrl = "https://github.com/maxliebscher/DocumentContextExtractor";

    private readonly TextBox _sourcePath = new();
    private readonly TextBox _keyword = new();
    private readonly ComboBox _smartFilter = new();
    private readonly ComboBox _caseSensitive = new();
    private readonly ComboBox _ignoreLength = new();
    private readonly ComboBox _highlightMatches = new();
    private readonly NumericUpDown _minWords = new();
    private readonly NumericUpDown _maxWords = new();
    private readonly ComboBox _format = new();
    private readonly ComboBox _themePicker = new();
    private readonly ComboBox _languagePicker = new();
    private readonly RichTextBox _preview = new();
    private readonly Label _title = new();
    private readonly Label _subtitle = new();
    private readonly Label _previewMeta = new();
    private readonly Label _status = new();
    private readonly Button _showMore = new();
    private readonly Button _showAll = new();
    private readonly Button _browse = new();
    private readonly Button _extract = new();
    private readonly Button _previewOnly = new();
    private readonly LinkLabel _githubLink = new();
    private readonly LinkLabel _aboutLink = new();
    private readonly ToolTip _tips = new();
    private readonly List<Button> _buttons = [];
    private readonly List<Label> _labels = [];
    private readonly List<Panel> _surfaces = [];
    private readonly List<Control> _inputs = [];

    private ExtractionResult? _lastResult;
    private int _previewLimit = DefaultPreviewLimit;
    private ThemePalette _theme = ThemePalette.CalmBurgundy;
    private UiLanguage _language;

    public MainForm()
    {
        _language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("de", StringComparison.OrdinalIgnoreCase)
            ? UiLanguage.German
            : UiLanguage.English;

        AutoScaleMode = AutoScaleMode.Dpi;
        Text = AppText.For(_language).WindowTitle;
        ClientSize = new Size(1140, 840);
        MinimumSize = new Size(1040, 760);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        Icon = LoadWindowIcon();
        AllowDrop = true;
        DragEnter += OnDragEnter;
        DragDrop += OnDragDrop;

        BuildUi();
        ApplyLanguage(_language);
        ApplyTheme(ThemePalette.CalmBurgundy);
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ColumnCount = 1,
            RowCount = 5
        };
        root.AutoScroll = true;
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(root);

        root.Controls.Add(BuildHeader());
        root.Controls.Add(BuildSourceRow());
        root.Controls.Add(BuildOptionsGrid());
        root.Controls.Add(BuildPreviewPanel());
        root.Controls.Add(BuildActionRow());
    }

    private Control BuildHeader()
    {
        var panel = CreateSurface();
        panel.Padding = new Padding(24, 22, 24, 22);
        panel.Margin = new Padding(0, 0, 0, 16);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 3,
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.Controls.Add(layout);

        _title.AutoSize = true;
        _title.Font = new Font("Segoe UI Semibold", 22, FontStyle.Bold);
        _title.Margin = new Padding(0, 0, 20, 6);
        _labels.Add(_title);
        layout.Controls.Add(_title, 0, 0);

        _subtitle.AutoSize = true;
        _subtitle.Margin = new Padding(0);
        _labels.Add(_subtitle);
        layout.Controls.Add(_subtitle, 0, 1);

        SetupCombo(
            _themePicker,
            ("Calm Burgundy", ThemePalette.CalmBurgundy),
            ("Dark Violet", ThemePalette.DarkViolet),
            ("Soft Slate", ThemePalette.SoftSlate));
        _themePicker.Width = 170;
        _themePicker.Margin = new Padding(10, 0, 0, 0);
        _themePicker.SelectedIndexChanged += (_, _) => ApplyTheme(SelectedValue<ThemePalette>(_themePicker));
        _inputs.Add(_themePicker);
        layout.Controls.Add(_themePicker, 1, 0);
        layout.SetRowSpan(_themePicker, 2);

        SetupCombo(
            _languagePicker,
            ("Deutsch", UiLanguage.German),
            ("English", UiLanguage.English));
        _languagePicker.Width = 125;
        _languagePicker.Margin = new Padding(10, 0, 0, 0);
        _languagePicker.SelectedItem = _languagePicker.Items.Cast<object>()
            .First(item => ((ComboItem<UiLanguage>)item).Value == _language);
        _languagePicker.SelectedIndexChanged += (_, _) => ApplyLanguage(SelectedValue<UiLanguage>(_languagePicker));
        _inputs.Add(_languagePicker);
        layout.Controls.Add(_languagePicker, 2, 0);
        layout.SetRowSpan(_languagePicker, 2);

        return panel;
    }

    private Control BuildSourceRow()
    {
        var panel = CreateSurface();
        panel.Padding = new Padding(20, 16, 16, 16);
        panel.Margin = new Padding(0, 0, 0, 16);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 3
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.Controls.Add(layout);

        layout.Controls.Add(CreateLabel(""), 0, 0);

        _inputs.Add(_sourcePath);
        _sourcePath.Dock = DockStyle.Fill;
        _sourcePath.MinimumSize = new Size(640, 34);
        layout.Controls.Add(_sourcePath, 1, 0);

        StyleButton(_browse);
        _browse.MinimumSize = new Size(132, 42);
        _browse.Margin = new Padding(10, 0, 0, 0);
        _browse.Click += (_, _) => BrowseForSource();
        layout.Controls.Add(_browse, 2, 0);

        return panel;
    }

    private Control BuildOptionsGrid()
    {
        var panel = CreateSurface();
        panel.Padding = new Padding(20, 18, 20, 14);
        panel.Margin = new Padding(0, 0, 0, 16);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 4,
            AutoSize = true
        };
        for (var i = 0; i < 4; i++)
        {
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }
        panel.Controls.Add(grid);

        _inputs.Add(_keyword);
        AddLabeledControl(grid, "", _keyword, 0, 0, 4);

        SetupBoolCombos();
        SetupCombo(_format, ("DOCX (.docx)", ".docx"), ("Markdown (.md)", ".md"), ("Text (.txt)", ".txt"));

        _minWords.Minimum = 0;
        _minWords.Maximum = 100000;
        _minWords.Value = 5;
        _maxWords.Minimum = 1;
        _maxWords.Maximum = 100000;
        _maxWords.Value = 150;
        _inputs.AddRange([_smartFilter, _caseSensitive, _ignoreLength, _highlightMatches, _format, _minWords, _maxWords]);

        AddLabeledControl(grid, "", _smartFilter, 0, 1);
        AddLabeledControl(grid, "", _caseSensitive, 1, 1);
        AddLabeledControl(grid, "", _minWords, 2, 1);
        AddLabeledControl(grid, "", _maxWords, 3, 1);
        AddLabeledControl(grid, "", _ignoreLength, 0, 2);
        AddLabeledControl(grid, "", _highlightMatches, 1, 2);
        AddLabeledControl(grid, "", _format, 2, 2);

        return panel;
    }

    private Control BuildPreviewPanel()
    {
        var panel = CreateSurface();
        panel.Dock = DockStyle.Fill;
        panel.Padding = new Padding(20);
        panel.Margin = new Padding(0, 0, 0, 16);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(layout);

        var previewHeader = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 10)
        };
        previewHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _previewMeta.AutoSize = true;
        _previewMeta.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
        _previewMeta.Anchor = AnchorStyles.Left;
        _previewMeta.Margin = new Padding(0, 8, 12, 0);
        _labels.Add(_previewMeta);
        previewHeader.Controls.Add(_previewMeta, 0, 0);

        layout.Controls.Add(previewHeader, 0, 0);

        _preview.Multiline = true;
        _preview.ScrollBars = RichTextBoxScrollBars.Vertical;
        _preview.ReadOnly = true;
        _preview.Font = new Font("Cascadia Mono", 10);
        _preview.BorderStyle = BorderStyle.None;
        _preview.Dock = DockStyle.Fill;
        _preview.MinimumSize = new Size(0, 300);
        _preview.DetectUrls = false;
        _inputs.Add(_preview);
        layout.Controls.Add(_preview, 0, 1);
        return panel;
    }

    private Control BuildActionRow()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            ColumnCount = 4,
            RowCount = 2,
            AutoSize = true
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        StyleButton(_previewOnly);
        _previewOnly.Padding = new Padding(16, 8, 16, 8);
        _previewOnly.AutoSize = false;
        _previewOnly.Size = new Size(168, 44);
        _previewOnly.MinimumSize = new Size(168, 44);
        _previewOnly.Margin = new Padding(0, 0, 10, 0);
        _previewOnly.TextAlign = ContentAlignment.MiddleCenter;
        _previewOnly.Click += (_, _) => RunPreview();
        panel.Controls.Add(_previewOnly, 0, 0);

        StyleButton(_showMore);
        _showMore.AutoSize = false;
        _showMore.Size = new Size(136, 44);
        _showMore.MinimumSize = new Size(136, 44);
        _showMore.Margin = new Padding(0, 0, 10, 0);
        _showMore.TextAlign = ContentAlignment.MiddleCenter;
        _showMore.Enabled = false;
        _showMore.Click += (_, _) => ExpandPreview(PreviewStep);
        panel.Controls.Add(_showMore, 1, 0);

        StyleButton(_showAll);
        _showAll.AutoSize = false;
        _showAll.Size = new Size(128, 44);
        _showAll.MinimumSize = new Size(128, 44);
        _showAll.Margin = new Padding(0, 0, 10, 0);
        _showAll.TextAlign = ContentAlignment.MiddleCenter;
        _showAll.Enabled = false;
        _showAll.Click += (_, _) => ShowAllPreview();
        panel.Controls.Add(_showAll, 2, 0);

        _extract.Tag = "primary";
        StyleButton(_extract);
        _extract.Padding = new Padding(16, 8, 16, 8);
        _extract.AutoSize = false;
        _extract.Size = new Size(220, 46);
        _extract.MinimumSize = new Size(220, 46);
        _extract.Anchor = AnchorStyles.Right;
        _extract.TextAlign = ContentAlignment.MiddleCenter;
        _extract.Click += (_, _) => RunExtraction();
        panel.Controls.Add(_extract, 3, 0);

        _status.AutoSize = true;
        _status.Dock = DockStyle.Fill;
        _status.TextAlign = ContentAlignment.MiddleLeft;
        _status.Margin = new Padding(0, 8, 0, 0);
        _labels.Add(_status);
        panel.Controls.Add(_status, 0, 1);
        panel.SetColumnSpan(_status, 3);

        var links = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(12, 0, 0, 0)
        };
        _githubLink.AutoSize = true;
        _githubLink.Margin = new Padding(0, 10, 12, 0);
        _githubLink.LinkClicked += (_, _) => OpenUrl(RepositoryUrl);
        _aboutLink.AutoSize = true;
        _aboutLink.Margin = new Padding(0, 10, 0, 0);
        _aboutLink.LinkClicked += (_, _) => ShowAbout();
        links.Controls.Add(_githubLink);
        links.Controls.Add(_aboutLink);
        panel.Controls.Add(links, 3, 1);

        return panel;
    }

    private Panel CreateSurface()
    {
        var panel = new CardPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            BorderRadius = 14
        };
        _surfaces.Add(panel);
        return panel;
    }

    private Label CreateLabel(string text)
    {
        var label = new Label
        {
            Text = text,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 12, 6)
        };
        _labels.Add(label);
        return label;
    }

    private Button CreateButton(string text, bool primary = false)
    {
        var button = new Button { Text = text, AutoSize = true, Tag = primary ? "primary" : "secondary" };
        StyleButton(button);
        return button;
    }

    private void StyleButton(Button button)
    {
        button.AutoSize = true;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.Cursor = Cursors.Hand;
        button.Padding = new Padding(12, 6, 12, 6);
        button.UseVisualStyleBackColor = false;
        _buttons.Add(button);
    }

    private void AddLabeledControl(
        TableLayoutPanel grid,
        string label,
        Control control,
        int column,
        int row,
        int columnSpan = 1)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            AutoSize = true,
            Margin = new Padding(0, 0, 18, 16)
        };
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.Controls.Add(CreateLabel(label), 0, 0);

        control.Dock = DockStyle.Fill;
        control.MinimumSize = new Size(0, 34);
        panel.Controls.Add(control, 0, 1);

        grid.Controls.Add(panel, column, row);
        if (columnSpan > 1)
        {
            grid.SetColumnSpan(panel, columnSpan);
        }
    }

    private static void SetupCombo<T>(ComboBox comboBox, params (string Label, T Value)[] items)
    {
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox.DisplayMember = nameof(ComboItem<T>.Label);
        comboBox.ValueMember = nameof(ComboItem<T>.Value);
        comboBox.Items.AddRange(items.Select(item => new ComboItem<T>(item.Label, item.Value)).Cast<object>().ToArray());
        comboBox.SelectedIndex = 0;
    }

    private void SetupBoolCombos()
    {
        SetupCombo(_smartFilter, ("On (stop at blank/#)", true), ("Off", false));
        SetupCombo(_caseSensitive, ("No", false), ("Yes", true));
        SetupCombo(_ignoreLength, ("No", false), ("Yes", true));
        SetupCombo(_highlightMatches, ("Yes", true), ("No", false));
        _highlightMatches.SelectedIndexChanged += (_, _) => ApplyPreviewHighlight();
    }

    private void ApplyLanguage(UiLanguage language)
    {
        _language = language;
        var text = AppText.For(language);

        Text = text.WindowTitle;
        _title.Text = text.WindowTitle;
        _subtitle.Text = text.Subtitle;
        _sourcePath.PlaceholderText = text.SourcePlaceholder;
        _keyword.PlaceholderText = text.KeywordPlaceholder;
        _preview.Text = _lastResult is null ? text.EmptyPreview : _preview.Text;
        _browse.Text = text.Browse;
        _extract.Text = text.ExtractAndSave;
        _previewOnly.Text = text.PreviewOnly;
        _showMore.Text = text.ShowMore;
        _showAll.Text = text.ShowAll;
        _githubLink.Text = text.GitHub;
        _aboutLink.Text = text.About;
        _previewMeta.Text = _lastResult is null ? text.Preview : string.Format(text.PreviewCount, _lastResult.Count, _lastResult.Count);

        SetLabelText(_sourcePath, text.SourceFile);
        SetLabelText(_keyword, text.KeywordLabel);
        SetLabelText(_smartFilter, text.SmartContext);
        SetLabelText(_caseSensitive, text.CaseSensitive);
        SetLabelText(_minWords, text.MinWords);
        SetLabelText(_maxWords, text.MaxWords);
        SetLabelText(_ignoreLength, text.IgnoreLength);
        SetLabelText(_highlightMatches, text.HighlightMatches);
        SetLabelText(_format, text.ExportFormat);

        RebuildBoolCombo(_smartFilter, SelectedValueOrDefault(_smartFilter, true), (text.OnStopAtBlank, true), (text.Off, false));
        RebuildBoolCombo(_caseSensitive, SelectedValueOrDefault(_caseSensitive, false), (text.No, false), (text.Yes, true));
        RebuildBoolCombo(_ignoreLength, SelectedValueOrDefault(_ignoreLength, false), (text.No, false), (text.Yes, true));
        RebuildBoolCombo(_highlightMatches, SelectedValueOrDefault(_highlightMatches, true), (text.Yes, true), (text.No, false));

        _tips.SetToolTip(_sourcePath, text.SourceTip);
        _tips.SetToolTip(_keyword, text.KeywordTip);
        _tips.SetToolTip(_smartFilter, text.SmartTip);
        _tips.SetToolTip(_ignoreLength, text.IgnoreLengthTip);
        _tips.SetToolTip(_minWords, text.MinTip);
        _tips.SetToolTip(_maxWords, text.MaxTip);
        _tips.SetToolTip(_showMore, text.ShowMoreTip);
        _tips.SetToolTip(_showAll, text.ShowAllTip);
        _tips.SetToolTip(_highlightMatches, text.HighlightMatchesTip);
        _tips.SetToolTip(_themePicker, text.ThemeTip);
        _tips.SetToolTip(_languagePicker, text.LanguageTip);
        _tips.SetToolTip(_githubLink, RepositoryUrl);

        if (_lastResult is not null)
        {
            RenderPreview();
        }
    }

    private void SetLabelText(Control control, string text)
    {
        if (control.Parent is not TableLayoutPanel panel)
        {
            return;
        }

        foreach (Control sibling in panel.Controls)
        {
            if (sibling is Label label)
            {
                label.Text = text;
                return;
            }
        }
    }

    private static bool SelectedValueOrDefault(ComboBox comboBox, bool fallback)
    {
        return comboBox.SelectedItem is ComboItem<bool> item ? item.Value : fallback;
    }

    private static void RebuildBoolCombo(ComboBox comboBox, bool selected, params (string Label, bool Value)[] items)
    {
        comboBox.Items.Clear();
        comboBox.Items.AddRange(items.Select(item => new ComboItem<bool>(item.Label, item.Value)).Cast<object>().ToArray());
        comboBox.SelectedItem = comboBox.Items.Cast<object>()
            .FirstOrDefault(item => ((ComboItem<bool>)item).Value == selected)
            ?? comboBox.Items[0];
    }

    private void ApplyTheme(ThemePalette theme)
    {
        _theme = theme;
        BackColor = theme.Background;
        ForeColor = theme.Text;

        foreach (var surface in _surfaces)
        {
            surface.BackColor = theme.Surface;
            if (surface is CardPanel card)
            {
                card.SurfaceColor = theme.Surface;
                card.BorderColor = theme.Border;
            }
        }

        foreach (var label in _labels)
        {
            label.ForeColor = label == _subtitle || label == _status ? theme.Muted : theme.Text;
        }

        foreach (var input in _inputs)
        {
            input.BackColor = theme.Input;
            input.ForeColor = theme.Text;
        }
        _preview.BackColor = theme.Preview;

        foreach (var button in _buttons)
        {
            var isPrimary = button.Tag as string == "primary";
            button.BackColor = isPrimary ? theme.Accent : theme.Button;
            button.ForeColor = isPrimary ? theme.AccentText : theme.Text;
            button.FlatAppearance.BorderColor = isPrimary ? theme.Accent : theme.Border;
            button.FlatAppearance.MouseOverBackColor = isPrimary ? theme.AccentHover : theme.ButtonHover;
        }

        _githubLink.LinkColor = theme.Accent;
        _githubLink.ActiveLinkColor = theme.AccentHover;
        _githubLink.VisitedLinkColor = theme.Accent;
        _aboutLink.LinkColor = theme.Accent;
        _aboutLink.ActiveLinkColor = theme.AccentHover;
        _aboutLink.VisitedLinkColor = theme.Accent;

        ApplyPreviewHighlight();
    }

    private void BrowseForSource()
    {
        using var dialog = new OpenFileDialog
        {
            Title = AppText.For(_language).SelectSourceFile,
            Filter = "Supported files|*.docx;*.md;*.markdown;*.txt;*.html;*.htm;*.rtf|Word documents|*.docx|Text and Markdown|*.txt;*.md;*.markdown|HTML|*.html;*.htm|RTF|*.rtf|All files|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _sourcePath.Text = dialog.FileName;
        }
    }

    private void RunPreview()
    {
        try
        {
            _previewLimit = DefaultPreviewLimit;
            _lastResult = ExtractCurrent();
            RenderPreview();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void RunExtraction()
    {
        try
        {
            _previewLimit = DefaultPreviewLimit;
            _lastResult = ExtractCurrent();
            RenderPreview();

            var extension = SelectedValue<string>(_format);
            using var dialog = new SaveFileDialog
            {
                Title = AppText.For(_language).SaveExtraction,
                FileName = NextFileName(_sourcePath.Text, _lastResult.FileNameBase, extension),
                Filter = "Word document|*.docx|Markdown|*.md|Text file|*.txt",
                FilterIndex = extension switch { ".md" => 2, ".txt" => 3, _ => 1 },
                DefaultExt = extension.TrimStart('.'),
                AddExtension = true,
                OverwritePrompt = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                _status.Text = string.Format(AppText.For(_language).SaveCancelled, _lastResult.Count);
                return;
            }

            Exporter.Export(_lastResult, dialog.FileName);
            _status.Text = string.Format(AppText.For(_language).Saved, _lastResult.Count, Path.GetFileName(dialog.FileName));
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void ExpandPreview(int additionalBlocks)
    {
        if (_lastResult is null)
        {
            return;
        }

        _previewLimit = Math.Min(_lastResult.Count, _previewLimit + additionalBlocks);
        RenderPreview();
    }

    private void ShowAllPreview()
    {
        if (_lastResult is null)
        {
            return;
        }

        if (_lastResult.Count > 500)
        {
            var answer = MessageBox.Show(
                this,
                AppText.For(_language).LargePreviewText,
                AppText.For(_language).LargePreviewTitle,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }
        }

        _previewLimit = _lastResult.Count;
        RenderPreview();
    }

    private void RenderPreview()
    {
        if (_lastResult is null)
        {
            _showMore.Enabled = false;
            _showAll.Enabled = false;
            return;
        }

        var preview = Exporter.BuildPreview(_lastResult, _previewLimit, labels: AppText.For(_language).PreviewLabels);
        _preview.Text = preview.Text;
        ApplyPreviewHighlight();
        _previewMeta.Text = string.Format(AppText.For(_language).PreviewCount, preview.IncludedBlocks, _lastResult.Count);
        _status.Text = preview.TruncatedByCharacters
            ? AppText.For(_language).PreviewLimitReached
            : string.Format(AppText.For(_language).Found, _lastResult.Count);
        _showMore.Enabled = preview.IncludedBlocks < _lastResult.Count && !preview.TruncatedByCharacters;
        _showAll.Enabled = preview.IncludedBlocks < _lastResult.Count && !preview.TruncatedByCharacters;
    }

    private void ApplyPreviewHighlight()
    {
        if (_preview.TextLength == 0)
        {
            return;
        }

        var originalStart = _preview.SelectionStart;
        var originalLength = _preview.SelectionLength;
        _preview.SelectAll();
        _preview.SelectionBackColor = _preview.BackColor;
        _preview.SelectionColor = _theme.Text;

        if (SelectedValue<bool>(_highlightMatches) && !string.IsNullOrWhiteSpace(_keyword.Text))
        {
            try
            {
                var regexOptions = RegexOptions.CultureInvariant;
                if (!SelectedValue<bool>(_caseSensitive))
                {
                    regexOptions |= RegexOptions.IgnoreCase;
                }

                var regex = new Regex(_keyword.Text, regexOptions, TimeSpan.FromSeconds(1));
                foreach (Match match in regex.Matches(_preview.Text))
                {
                    if (!match.Success || match.Length == 0)
                    {
                        continue;
                    }

                    _preview.Select(match.Index, match.Length);
                    _preview.SelectionBackColor = _theme.Highlight;
                    _preview.SelectionColor = _theme.HighlightText;
                }
            }
            catch (ArgumentException)
            {
                // Invalid regex is reported by extraction; preview highlighting just stays off.
            }
            catch (RegexMatchTimeoutException)
            {
                // Keep the preview responsive for pathological regexes.
            }
        }

        _preview.Select(Math.Min(originalStart, _preview.TextLength), 0);
    }

    private ExtractionResult ExtractCurrent()
    {
        var paragraphs = DocumentReader.ReadParagraphs(_sourcePath.Text);
        var options = new ExtractionOptions(
            _keyword.Text,
            SelectedValue<bool>(_smartFilter),
            (int)_minWords.Value,
            (int)_maxWords.Value,
            SelectedValue<bool>(_ignoreLength),
            SelectedValue<bool>(_caseSensitive));

        return ExtractionEngine.Extract(paragraphs, options);
    }

    private static string NextFileName(string sourcePath, string baseName, string extension)
    {
        var directory = Path.GetDirectoryName(sourcePath);
        if (string.IsNullOrWhiteSpace(directory))
        {
            directory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }

        var counter = 1;
        while (true)
        {
            var candidate = Path.Combine(directory, $"{baseName}-{counter}{extension}");
            if (!File.Exists(candidate))
            {
                return candidate;
            }

            counter++;
        }
    }

    private static T SelectedValue<T>(ComboBox comboBox)
    {
        return ((ComboItem<T>)comboBox.SelectedItem!).Value;
    }

    private void ShowError(Exception ex)
    {
        _status.Text = "Error.";
        MessageBox.Show(this, ex.Message, AppText.For(_language).ExtractionFailed, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void ShowAbout()
    {
        var text = AppText.For(_language);
        MessageBox.Show(this, text.AboutText, text.AboutTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void OpenUrl(string url)
    {
        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    }

    private static Icon? LoadWindowIcon()
    {
        return Icon.ExtractAssociatedIcon(Application.ExecutablePath);
    }

    private void OnDragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
        {
            e.Effect = DragDropEffects.Copy;
        }
    }

    private void OnDragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } files)
        {
            _sourcePath.Text = files[0];
        }
    }

    private sealed record ComboItem<T>(string Label, T Value);

    public enum UiLanguage
    {
        German,
        English
    }

    private sealed record ThemePalette(
        string Name,
        Color Background,
        Color Surface,
        Color Input,
        Color Preview,
        Color Text,
        Color Muted,
        Color Border,
        Color Button,
        Color ButtonHover,
        Color Accent,
        Color AccentHover,
        Color AccentText,
        Color Highlight,
        Color HighlightText)
    {
        public static readonly ThemePalette CalmBurgundy = new(
            "Calm Burgundy",
            Color.FromArgb(250, 245, 246),
            Color.FromArgb(255, 255, 255),
            Color.FromArgb(255, 250, 251),
            Color.FromArgb(255, 253, 253),
            Color.FromArgb(44, 24, 32),
            Color.FromArgb(117, 87, 96),
            Color.FromArgb(238, 218, 222),
            Color.FromArgb(255, 247, 248),
            Color.FromArgb(246, 226, 230),
            Color.FromArgb(136, 35, 63),
            Color.FromArgb(112, 26, 52),
            Color.White,
            Color.FromArgb(125, 29, 58),
            Color.White);

        public static readonly ThemePalette DarkViolet = new(
            "Dark Violet",
            Color.FromArgb(18, 16, 28),
            Color.FromArgb(31, 27, 46),
            Color.FromArgb(42, 37, 61),
            Color.FromArgb(36, 31, 54),
            Color.FromArgb(244, 240, 255),
            Color.FromArgb(181, 170, 205),
            Color.FromArgb(76, 67, 101),
            Color.FromArgb(48, 42, 69),
            Color.FromArgb(62, 54, 86),
            Color.FromArgb(139, 92, 246),
            Color.FromArgb(124, 58, 237),
            Color.White,
            Color.FromArgb(251, 191, 36),
            Color.FromArgb(24, 16, 28));

        public static readonly ThemePalette SoftSlate = new(
            "Soft Slate",
            Color.FromArgb(246, 248, 251),
            Color.FromArgb(255, 255, 255),
            Color.FromArgb(249, 250, 252),
            Color.FromArgb(255, 255, 255),
            Color.FromArgb(21, 32, 43),
            Color.FromArgb(91, 107, 124),
            Color.FromArgb(220, 227, 235),
            Color.FromArgb(241, 245, 249),
            Color.FromArgb(226, 232, 240),
            Color.FromArgb(15, 118, 110),
            Color.FromArgb(13, 101, 94),
            Color.White,
            Color.FromArgb(15, 118, 110),
            Color.White);
    }

    private sealed class CardPanel : Panel
    {
        public int BorderRadius { get; set; } = 14;
        public Color BorderColor { get; set; } = Color.FromArgb(238, 218, 222);
        public Color SurfaceColor { get; set; } = Color.White;

        public CardPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), BorderRadius);
            using var fill = new SolidBrush(SurfaceColor);
            using var border = new Pen(BorderColor, 1);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(border, path);
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (Width <= 0 || Height <= 0)
            {
                return;
            }

            using var path = RoundedRect(new Rectangle(0, 0, Width, Height), BorderRadius);
            var oldRegion = Region;
            Region = new Region(path);
            oldRegion?.Dispose();
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            var path = new GraphicsPath();
            if (diameter <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
