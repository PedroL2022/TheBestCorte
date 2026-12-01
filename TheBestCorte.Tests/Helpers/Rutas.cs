namespace TheBestCorte.Tests.Helpers;

public static class Rutas
{
    public static string Raiz
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !dir.GetFiles("*.sln*").Any())
                dir = dir.Parent;
            return dir?.FullName ?? AppContext.BaseDirectory;
        }
    }

    public static string Screenshots => Directory.CreateDirectory(Path.Combine(Raiz, "screenshots")).FullName;
    public static string Reports => Directory.CreateDirectory(Path.Combine(Raiz, "reports")).FullName;
}