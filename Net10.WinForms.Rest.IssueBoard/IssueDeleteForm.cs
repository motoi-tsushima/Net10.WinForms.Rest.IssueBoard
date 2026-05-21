using Shared.Rest.IssueBoard.Dtos;

namespace Net10.WinForms.Rest.IssueBoard;

internal class IssueDeleteForm : Form
{
    private readonly IssueApiClient _api;
    private readonly IssueDetailDto _issue;

    public IssueDeleteForm(IssueApiClient api, IssueDetailDto issue)
    {
        _api = api;
        _issue = issue;
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        Text = "課題削除確認";
        Size = new Size(700, 640);
        MinimumSize = new Size(600, 540);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.Sizable;

        var outer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1
        };
        outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        outer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        outer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var lblConfirm = new Label
        {
            Text = "この課題を削除してもよろしいですか？",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font(Font.FontFamily, 11f, FontStyle.Bold),
            ForeColor = Color.DarkRed
        };
        outer.Controls.Add(lblConfirm, 0, 0);

        var tableLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(12, 4, 12, 4),
            AutoScroll = false
        };
        tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tableLayout.RowCount = 9;

        int row = 0;

        AddLabelRow(tableLayout, row++, "記入者氏名", _issue.AuthorName);
        AddLabelRow(tableLayout, row++, "登録日時", _issue.CreatedAt.ToString("yyyy/MM/dd HH:mm:ss"));
        AddLabelRow(tableLayout, row++, "カテゴリ", _issue.Category ?? "-");
        AddLabelRow(tableLayout, row++, "課題タイトル", _issue.Title);

        tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        tableLayout.Controls.Add(new Label { Text = "課題の文面", Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 4, 0, 0) }, 0, row);
        var rtbDesc = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = SystemColors.Control, ScrollBars = RichTextBoxScrollBars.Vertical, Text = _issue.Description };
        tableLayout.Controls.Add(rtbDesc, 1, row++);

        AddLabelRow(tableLayout, row++, "現在の状況", _issue.Status.ToString());

        tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        tableLayout.Controls.Add(new Label { Text = "解決の文面", Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 4, 0, 0) }, 0, row);
        var rtbRes = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = SystemColors.Control, ScrollBars = RichTextBoxScrollBars.Vertical, Text = _issue.Resolution ?? "" };
        tableLayout.Controls.Add(rtbRes, 1, row++);

        AddLabelRow(tableLayout, row++, "解決担当者名", _issue.ResolverName ?? "");
        AddLabelRow(tableLayout, row++, "最終結果日時", _issue.ResolvedAt?.ToString("yyyy/MM/dd HH:mm:ss") ?? "");

        outer.Controls.Add(tableLayout, 0, 1);

        var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 50 };
        var btnDelete = new Button { Text = "削除", Width = 80, Height = 34, Left = 12, Top = 8, BackColor = Color.IndianRed, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        var btnBack = new Button { Text = "戻る", Width = 80, Height = 34, Left = 100, Top = 8 };
        btnDelete.Click += async (_, _) => await DeleteAsync();
        btnBack.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        btnPanel.Controls.AddRange([btnDelete, btnBack]);

        Controls.Add(outer);
        Controls.Add(btnPanel);
    }

    private static void AddLabelRow(TableLayoutPanel table, int row, string header, string value)
    {
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        table.Controls.Add(new Label { Text = header, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        table.Controls.Add(new Label { Text = value, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 1, row);
    }

    private async Task DeleteAsync()
    {
        try
        {
            await _api.DeleteAsync(_issue.Id);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"削除に失敗しました。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
