using Shared.Rest.IssueBoard.Dtos;
using Shared.Rest.IssueBoard.Enums;

namespace Net10.WinForms.Rest.IssueBoard;

internal class IssueEditForm : Form
{
    private readonly IssueApiClient _api;
    private readonly IssueDetailDto _issue;

    private TextBox _txtCategory = null!;
    private TextBox _txtTitle = null!;
    private RichTextBox _rtbDescription = null!;
    private ComboBox _cmbStatus = null!;
    private RichTextBox _rtbResolution = null!;
    private TextBox _txtResolverName = null!;
    private Button _btnUpdate = null!;
    private Button _btnBack = null!;
    private Label _lblError = null!;

    public IssueEditForm(IssueApiClient api, IssueDetailDto issue)
    {
        _api = api;
        _issue = issue;
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        Text = "課題内容編集";
        Size = new Size(680, 660);
        MinimumSize = new Size(560, 560);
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
        tableLayout.RowCount = 10;

        int row = 0;

        // 記入者氏名（読取専用）
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tableLayout.Controls.Add(new Label { Text = "記入者氏名", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        tableLayout.Controls.Add(new Label { Text = _issue.AuthorName, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 1, row++);

        // 登録日時（読取専用）
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tableLayout.Controls.Add(new Label { Text = "登録日時", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        tableLayout.Controls.Add(new Label { Text = _issue.CreatedAt.ToString("yyyy/MM/dd HH:mm:ss"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 1, row++);

        // カテゴリ
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tableLayout.Controls.Add(new Label { Text = "カテゴリ", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        _txtCategory = new TextBox { Dock = DockStyle.Fill, MaxLength = 30, Text = _issue.Category ?? "" };
        tableLayout.Controls.Add(_txtCategory, 1, row++);

        // 課題タイトル
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tableLayout.Controls.Add(new Label { Text = "課題タイトル *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        _txtTitle = new TextBox { Dock = DockStyle.Fill, MaxLength = 100, Text = _issue.Title };
        tableLayout.Controls.Add(_txtTitle, 1, row++);

        // 課題の文面
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        tableLayout.Controls.Add(new Label { Text = "課題の文面 *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 4, 0, 0) }, 0, row);
        _rtbDescription = new RichTextBox { Dock = DockStyle.Fill, ScrollBars = RichTextBoxScrollBars.Vertical, Text = _issue.Description };
        tableLayout.Controls.Add(_rtbDescription, 1, row++);

        // 現在の状況
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tableLayout.Controls.Add(new Label { Text = "現在の状況 *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        _cmbStatus = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (IssueStatus s in Enum.GetValues<IssueStatus>())
            _cmbStatus.Items.Add(s.ToString());
        _cmbStatus.SelectedIndex = (int)_issue.Status;
        tableLayout.Controls.Add(_cmbStatus, 1, row++);

        // 解決の文面
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        tableLayout.Controls.Add(new Label { Text = "解決の文面", Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 4, 0, 0) }, 0, row);
        _rtbResolution = new RichTextBox { Dock = DockStyle.Fill, ScrollBars = RichTextBoxScrollBars.Vertical, Text = _issue.Resolution ?? "" };
        tableLayout.Controls.Add(_rtbResolution, 1, row++);

        // 解決担当者名
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tableLayout.Controls.Add(new Label { Text = "解決担当者名", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        _txtResolverName = new TextBox { Dock = DockStyle.Fill, MaxLength = 50, Text = _issue.ResolverName ?? "" };
        tableLayout.Controls.Add(_txtResolverName, 1, row++);

        // 最終結果日時（読取専用・自動設定）
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tableLayout.Controls.Add(new Label { Text = "最終結果日時", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        tableLayout.Controls.Add(new Label { Text = "（更新時に自動設定）", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = SystemColors.GrayText }, 1, row++);

        // エラーラベル
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        _lblError = new Label { Dock = DockStyle.Fill, ForeColor = Color.Red, TextAlign = ContentAlignment.MiddleLeft };
        tableLayout.SetColumnSpan(_lblError, 2);
        tableLayout.Controls.Add(_lblError, 0, row++);

        var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 50 };
        _btnUpdate = new Button { Text = "更新", Width = 80, Height = 34, Left = 12, Top = 8 };
        _btnBack = new Button { Text = "戻る", Width = 80, Height = 34, Left = 100, Top = 8 };
        _btnUpdate.Click += BtnUpdate_Click;
        _btnBack.Click += (_, _) => Close();
        btnPanel.Controls.AddRange([_btnUpdate, _btnBack]);

        Controls.Add(tableLayout);
        Controls.Add(btnPanel);
    }

    private async void BtnUpdate_Click(object? sender, EventArgs e)
    {
        _lblError.Text = "";
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(_txtTitle.Text)) errors.Add("課題タイトルは必須です。");
        else if (_txtTitle.Text.Length > 100) errors.Add("課題タイトルは100文字以内です。");
        if (string.IsNullOrWhiteSpace(_rtbDescription.Text)) errors.Add("課題の文面は必須です。");
        else if (_rtbDescription.Text.Length > 2000) errors.Add("課題の文面は2000文字以内です。");
        if (!string.IsNullOrEmpty(_txtCategory.Text) && _txtCategory.Text.Length > 30)
            errors.Add("カテゴリは30文字以内です。");
        if (!string.IsNullOrEmpty(_rtbResolution.Text) && _rtbResolution.Text.Length > 2000)
            errors.Add("解決の文面は2000文字以内です。");
        if (!string.IsNullOrEmpty(_txtResolverName.Text) && _txtResolverName.Text.Length > 50)
            errors.Add("解決担当者名は50文字以内です。");

        if (errors.Count > 0)
        {
            _lblError.Text = string.Join(" / ", errors);
            return;
        }

        try
        {
            var dto = new IssueUpdateDto
            {
                Category = string.IsNullOrWhiteSpace(_txtCategory.Text) ? null : _txtCategory.Text.Trim(),
                Title = _txtTitle.Text.Trim(),
                Description = _rtbDescription.Text,
                Status = (IssueStatus)_cmbStatus.SelectedIndex,
                Resolution = string.IsNullOrWhiteSpace(_rtbResolution.Text) ? null : _rtbResolution.Text,
                ResolverName = string.IsNullOrWhiteSpace(_txtResolverName.Text) ? null : _txtResolverName.Text.Trim()
            };
            await _api.UpdateAsync(_issue.Id, dto);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"更新に失敗しました。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
