using Shared.Rest.IssueBoard.Dtos;

namespace Net10.WinForms.Rest.IssueBoard;

internal class IssueDetailForm : Form
{
    private readonly IssueApiClient _api;
    private readonly int _issueId;
    private IssueDetailDto? _issue;

    private Label _lblAuthorName = null!;
    private Label _lblCreatedAt = null!;
    private Label _lblCategory = null!;
    private Label _lblTitle = null!;
    private RichTextBox _rtbDescription = null!;
    private Label _lblStatus = null!;
    private RichTextBox _rtbResolution = null!;
    private Label _lblResolverName = null!;
    private Label _lblResolvedAt = null!;
    private Button _btnEdit = null!;
    private Button _btnDelete = null!;
    private Button _btnBack = null!;

    public IssueDetailForm(IssueApiClient api, int issueId)
    {
        _api = api;
        _issueId = issueId;
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        Text = "課題内容表示";
        Size = new Size(700, 620);
        MinimumSize = new Size(600, 500);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.Sizable;

        var tableLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(12, 8, 12, 4),
            AutoScroll = false
        };
        tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        int row = 0;
        tableLayout.RowCount = 10;

        AddLabelRow(tableLayout, row++, "記入者氏名", out _lblAuthorName);
        AddLabelRow(tableLayout, row++, "登録日時", out _lblCreatedAt);
        AddLabelRow(tableLayout, row++, "カテゴリ", out _lblCategory);
        AddLabelRow(tableLayout, row++, "課題タイトル", out _lblTitle);

        tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        var headerDesc = new Label { Text = "課題の文面", Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 4, 0, 0) };
        _rtbDescription = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = SystemColors.Control, ScrollBars = RichTextBoxScrollBars.Vertical, BorderStyle = BorderStyle.Fixed3D };
        tableLayout.Controls.Add(headerDesc, 0, row);
        tableLayout.Controls.Add(_rtbDescription, 1, row++);

        AddLabelRow(tableLayout, row++, "現在の状況", out _lblStatus);

        tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        var headerRes = new Label { Text = "解決の文面", Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 4, 0, 0) };
        _rtbResolution = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = SystemColors.Control, ScrollBars = RichTextBoxScrollBars.Vertical, BorderStyle = BorderStyle.Fixed3D };
        tableLayout.Controls.Add(headerRes, 0, row);
        tableLayout.Controls.Add(_rtbResolution, 1, row++);

        AddLabelRow(tableLayout, row++, "解決担当者名", out _lblResolverName);
        AddLabelRow(tableLayout, row++, "最終結果日時", out _lblResolvedAt);

        // RowStyles for label rows (absolute height)
        for (int i = 0; i < tableLayout.RowStyles.Count; i++)
        {
            if (tableLayout.RowStyles[i].SizeType == SizeType.AutoSize)
                tableLayout.RowStyles[i] = new RowStyle(SizeType.Absolute, 28);
        }

        var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 50 };
        _btnEdit = new Button { Text = "編集", Width = 80, Height = 34, Left = 12, Top = 8 };
        _btnDelete = new Button { Text = "削除", Width = 80, Height = 34, Left = 100, Top = 8 };
        _btnBack = new Button { Text = "戻る", Width = 80, Height = 34, Left = 188, Top = 8 };
        _btnEdit.Click += BtnEdit_Click;
        _btnDelete.Click += BtnDelete_Click;
        _btnBack.Click += (_, _) => Close();
        btnPanel.Controls.AddRange([_btnEdit, _btnDelete, _btnBack]);

        Controls.Add(tableLayout);
        Controls.Add(btnPanel);
    }

    private static void AddLabelRow(TableLayoutPanel table, int row, string header, out Label valueLabel)
    {
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var h = new Label { Text = header, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        var v = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        table.Controls.Add(h, 0, row);
        table.Controls.Add(v, 1, row);
        valueLabel = v;
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            _issue = await _api.GetByIdAsync(_issueId);
            if (_issue is null) { Close(); return; }
            _lblAuthorName.Text = _issue.AuthorName;
            _lblCreatedAt.Text = _issue.CreatedAt.ToString("yyyy/MM/dd HH:mm:ss");
            _lblCategory.Text = _issue.Category ?? "-";
            _lblTitle.Text = _issue.Title;
            _rtbDescription.Text = _issue.Description;
            _lblStatus.Text = _issue.Status.ToString();
            _rtbResolution.Text = _issue.Resolution ?? "";
            _lblResolverName.Text = _issue.ResolverName ?? "";
            _lblResolvedAt.Text = _issue.ResolvedAt?.ToString("yyyy/MM/dd HH:mm:ss") ?? "";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"データの取得に失敗しました。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private async void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_issue is null) return;
        using var form = new IssueEditForm(_api, _issue);
        form.ShowDialog(this);
        await LoadAsync();
    }

    private async void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_issue is null) return;
        using var form = new IssueDeleteForm(_api, _issue);
        var result = form.ShowDialog(this);
        if (result == DialogResult.OK)
            Close();
        else
            await LoadAsync();
    }
}
