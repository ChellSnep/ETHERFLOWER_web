using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EtherFlower.Tests.Infrastructure;

/// <summary>
/// Uruchamia całe API w pamięci (z prawdziwym routingiem, autoryzacją i EF Core), wskazując bazę z kontenera.
/// Konfigurację przekazujemy zmiennymi środowiskowymi, bo Program.cs odczytuje ją zaraz na starcie.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@test.local";
    public const string AdminPassword = "AdminTest123";

    private readonly Dictionary<string, string?> _previous = new();

    public string PdfDirectory { get; } = Path.Combine(Path.GetTempPath(), "etherflower-tests-" + Guid.NewGuid().ToString("N"));

    public ApiFactory(string connectionString)
    {
        Directory.CreateDirectory(PdfDirectory);

        SetEnvironment("ConnectionStrings__Default", connectionString);
        SetEnvironment("Jwt__Key", "klucz-testowy-klucz-testowy-klucz-testowy-123");
        SetEnvironment("Admin__Email", AdminEmail);
        SetEnvironment("Admin__Password", AdminPassword);
        SetEnvironment("Storage__PdfPath", PdfDirectory);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.UseEnvironment("Development");

    private void SetEnvironment(string name, string value)
    {
        _previous[name] = Environment.GetEnvironmentVariable(name);
        Environment.SetEnvironmentVariable(name, value);
    }

    public void RestoreEnvironment()
    {
        foreach (var (name, value) in _previous)
            Environment.SetEnvironmentVariable(name, value);

        try
        {
            Directory.Delete(PdfDirectory, recursive: true);
        }
        catch (IOException)
        {
            // katalog tymczasowy – system i tak go posprząta
        }
    }
}
