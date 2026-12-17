namespace CorreiosAutomacao.Support;

/// <summary>
/// CORREIOS_MODE=simulated (default): local pages, no captcha, for CI.
/// CORREIOS_MODE=real: Correios website, with a person solving the captcha.
/// </summary>
public static class Settings
{
    public static bool RealSite { get; } = ReadMode();

    public static string HomeUrl => RealSite
        ? "https://www.correios.com.br/"
        : new Uri(Path.Combine(AppContext.BaseDirectory, "Simulador", "index.html")).AbsoluteUri;

    /// <summary>On the real site, the timeout includes the person typing the captcha.</summary>
    public static TimeSpan ResultTimeout => RealSite ? TimeSpan.FromMinutes(3) : TimeSpan.FromSeconds(5);

    public static TimeSpan PageTimeout => TimeSpan.FromSeconds(RealSite ? 30 : 5);

    private static bool ReadMode()
    {
        var mode = Environment.GetEnvironmentVariable("CORREIOS_MODE") ?? "simulated";
        return mode switch
        {
            "simulated" => false,
            "real" => true,
            _ => throw new InvalidOperationException($"Invalid CORREIOS_MODE: '{mode}'. Use 'simulated' or 'real'.")
        };
    }
}
