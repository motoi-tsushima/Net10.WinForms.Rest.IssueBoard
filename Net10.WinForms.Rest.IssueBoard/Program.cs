namespace Net10.WinForms.Rest.IssueBoard
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new IssueListForm());
        }
    }
}
