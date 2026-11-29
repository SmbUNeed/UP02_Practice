namespace Bicycles.Services;

public static class AppConfig
{
    public static string AppName { get; set; } = "App";
    public static ICoreDbContext DbContext { get; set; } = null!;
}
