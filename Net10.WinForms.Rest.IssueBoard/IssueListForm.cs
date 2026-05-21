using Shared.Rest.IssueBoard.Dtos;

namespace Net10.WinForms.Rest.IssueBoard;

internal class IssueListForm : Form
{
    private readonly IssueApiClient _api = new();
    private DataGridView _grid = null!;
    private Button _btnCreate = null!;
    private Button _btnExit = null!;
    private List<IssueListItemDto> _issues = [];

    public IssueListForm()
    {
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        Text = "課題一覧";
        Size = new Size(1000, 620);
        MinimumSize = new Size(800, 500);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.Sizable;

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = SystemColors.Window
        };
        _grid.CellDoubleClick += Grid_CellDoubleClick;

        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "AuthorName", HeaderText = "記入者氏名", FillWeight = 12 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "CreatedAt", HeaderText = "登録日時", FillWeight = 14 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Category", HeaderText = "カテゴリ", FillWeight = 10 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "課題タイトル", FillWeight = 28 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "状況", FillWeight = 12 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ResolverName", HeaderText = "解決担当者", FillWeight = 12 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ResolvedAt", HeaderText = "最終結果日時", FillWeight = 14 });

        var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 50 };

        _btnCreate = new Button { Text = "課題登録", Width = 100, Height = 34, Left = 12, Top = 8 };
        _btnCreate.Click += BtnCreate_Click;

        _btnExit = new Button { Text = "終了", Width = 80, Height = 34, Left = 120, Top = 8 };
        _btnExit.Click += (_, _) => Application.Exit();

        btnPanel.Controls.AddRange([_btnCreate, _btnExit]);

        Controls.Add(_grid);
        Controls.Add(btnPanel);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await LoadIssuesAsync();
    }

    private async Task LoadIssuesAsync()
    {
        try
        {
            _issues = await _api.GetAllAsync();
            _grid.Rows.Clear();
            foreach (var issue in _issues)
            {
                _grid.Rows.Add(
                    issue.AuthorName,
                    issue.CreatedAt.ToString("yyyy/MM/dd HH:mm"),
                    issue.Category ?? "",
                    issue.Title,
                    issue.Status.ToString(),
                    issue.ResolverName ?? "",
                    issue.ResolvedAt?.ToString("yyyy/MM/dd HH:mm") ?? "");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"データの取得に失敗しました。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _issues.Count) return;
        var issue = _issues[e.RowIndex];
        using var form = new IssueDetailForm(_api, issue.Id);
        form.ShowDialog(this);
        await LoadIssuesAsync();
    }

    private async void BtnCreate_Click(object? sender, EventArgs e)
    {
        using var form = new IssueCreateForm(_api);
        form.ShowDialog(this);
        await LoadIssuesAsync();
    }
}
