namespace NuF_Job_Erfassung;

internal static class Program {
    [STAThread]
    private static void Main() {
        ApplicationConfiguration.Initialize();
        Application.Run(new TokenForm());
    }
}
