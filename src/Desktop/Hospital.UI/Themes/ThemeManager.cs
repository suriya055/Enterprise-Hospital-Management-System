namespace Hospital.UI.Themes;

public enum ApplicationTheme
{
    Light,
    Dark,
    HighContrast
}

public static class ThemeManager
{
    public static ApplicationTheme CurrentTheme { get; private set; } = ApplicationTheme.Light;

    public static void ApplyTheme(ApplicationTheme theme)
    {
        CurrentTheme = theme;
    }
}
