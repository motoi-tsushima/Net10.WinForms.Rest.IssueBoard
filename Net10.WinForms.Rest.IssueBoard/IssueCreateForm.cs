using Shared.Rest.IssueBoard.Dtos;

namespace Net10.WinForms.Rest.IssueBoard;

internal class IssueCreateForm : Form
{
    private readonly IssueApiClient _api;
    private TextBox _txtAuthorName = null!;
    private TextBox _txtCategory = null!;
    private TextBox _txtTitle = null!;
    private RichTextBox _rtbDescription = null!;
    private Button _btnRegister = null!;
    private Button _btnBack = null!;
    private Label _lblError = null!;

    public IssueCreateForm(IssueApiClient api)
    {
        _api = api;
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        Text = "課題新規登録";
        Size = new Size(640, 520);
        MinimumSize = new Size(500, 440);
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
        tableLayout.RowCount = 6;

        int row = 0;

        // 記入者氏名
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tableLayout.Controls.Add(new Label { Text = "記入者氏名 *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        _txtAuthorName = new TextBox { Dock = DockStyle.Fill, MaxLength = 50, Text = AppConfig.LoadAuthorName() };
        tableLayout.Controls.Add(_txtAuthorName, 1, row++);

        // カテゴリ
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tableLayout.Controls.Add(new Label { Text = "カテゴリ", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        _txtCategory = new TextBox { Dock = DockStyle.Fill, MaxLength = 30 };
        tableLayout.Controls.Add(_txtCategory, 1, row++);

        // 課題タイトル
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tableLayout.Controls.Add(new Label { Text = "課題タイトル *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        _txtTitle = new TextBox { Dock = DockStyle.Fill, MaxLength = 100 };
        tableLayout.Controls.Add(_txtTitle, 1, row++);

        // 課題の文面
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tableLayout.Controls.Add(new Label { Text = "課題の文面 *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 4, 0, 0) }, 0, row);
        _rtbDescription = new RichTextBox { Dock = DockStyle.Fill, ScrollBars = RichTextBoxScrollBars.Vertical };
        tableLayout.Controls.Add(_rtbDescription, 1, row++);

        // エラーラベル
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        _lblError = new Label { Dock = DockStyle.Fill, ForeColor = Color.Red, TextAlign = ContentAlignment.MiddleLeft };
        tableLayout.SetColumnSpan(_lblError, 2);
        tableLayout.Controls.Add(_lblError, 0, row++);

        var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 50 };
        _btnRegister = new Button { Text = "登録", Width = 80, Height = 34, Left = 12, Top = 8 };
        _btnBack = new Button { Text = "戻る", Width = 80, Height = 34, Left = 100, Top = 8 };
        _btnRegister.Click += BtnRegister_Click;
        _btnBack.Click += (_, _) => Close();
        btnPanel.Controls.AddRange([_btnRegister, _btnBack]);

        Controls.Add(tableLayout);
        Controls.Add(btnPanel);
    }

    private async void BtnRegister_Click(object? sender, EventArgs e)
    {
        _lblError.Text = "";
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(_txtAuthorName.Text)) errors.Add("記入者氏名は必須です。");
        else if (_txtAuthorName.Text.Length > 50) errors.Add("記入者氏名は50文字以内です。");
        if (string.IsNullOrWhiteSpace(_txtTitle.Text)) errors.Add("課題タイトルは必須です。");
        else if (_txtTitle.Text.Length > 100) errors.Add("課題タイトルは100文字以内です。");
        if (string.IsNullOrWhiteSpace(_rtbDescription.Text)) errors.Add("課題の文面は必須です。");
        else if (_rtbDescription.Text.Length > 2000) errors.Add("課題の文面は2000文字以内です。");
        if (!string.IsNullOrEmpty(_txtCategory.Text) && _txtCategory.Text.Length > 30)
            errors.Add("カテゴリは30文字以内です。");

        if (errors.Count > 0)
        {
            _lblError.Text = string.Join(" / ", errors);
            return;
        }

        try
        {
            var dto = new IssueCreateDto
            {
                AuthorName = _txtAuthorName.Text.Trim(),
                Category = string.IsNullOrWhiteSpace(_txtCategory.Text) ? null : _txtCategory.Text.Trim(),
                Title = _txtTitle.Text.Trim(),
                Description = _rtbDescription.Text
            };
            await _api.CreateAsync(dto);
            AppConfig.SaveAuthorName(dto.AuthorName);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"登録に失敗しました。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
