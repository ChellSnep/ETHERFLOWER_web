using System.Text;
using Microsoft.Extensions.Options;

namespace EtherFlower.Api.Storage;

public class StorageOptions
{
    /// <summary>Folder z plikami PDF, względem folderu projektu API.</summary>
    public string PdfPath { get; set; } = "../../storage/pdf";
}

public record SavedPdf(string? Error, string FileName = "", long SizeBytes = 0);

public class PdfStorage(IOptions<StorageOptions> options, IWebHostEnvironment env)
{
    public const long MaxFileBytes = 20 * 1024 * 1024;

    public string RootPath { get; } = Path.GetFullPath(Path.Combine(env.ContentRootPath, options.Value.PdfPath));

    /// <summary>Zwraca plik z folderu PDF albo null, gdy nie istnieje.</summary>
    public FileInfo? Find(string fileName)
    {
        // Path.GetFileName odcina ewentualne "..\..\" – nie wyjdziemy poza folder z PDF-ami.
        var file = new FileInfo(Path.Combine(RootPath, Path.GetFileName(fileName)));
        return file.Exists ? file : null;
    }

    /// <summary>
    /// Zapisuje przesłany plik jako {slug}.pdf. Nazwę ustalamy sami (slug przeszedł walidację wzorcem [a-z0-9-]),
    /// więc nazwa z przeglądarki nie wpływa na ścieżkę. Sprawdzamy rozmiar, rozszerzenie i nagłówek "%PDF-".
    /// </summary>
    public async Task<SavedPdf> SaveAsync(IFormFile file, string slug, CancellationToken ct)
    {
        if (file.Length == 0 || file.Length > MaxFileBytes)
            return new SavedPdf("Plik musi mieć od 1 B do 20 MB.");

        if (!string.Equals(Path.GetExtension(file.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
            return new SavedPdf("Dozwolone są tylko pliki z rozszerzeniem .pdf.");

        await using var input = file.OpenReadStream();
        var header = new byte[5];
        var read = await input.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
        if (read < header.Length || Encoding.ASCII.GetString(header) != "%PDF-")
            return new SavedPdf("Wskazany plik nie jest prawidłowym dokumentem PDF.");

        Directory.CreateDirectory(RootPath);
        var fileName = $"{slug}.pdf";

        await using (var output = File.Create(Path.Combine(RootPath, fileName)))
        {
            await output.WriteAsync(header, ct);
            await input.CopyToAsync(output, ct);
        }

        return new SavedPdf(null, fileName, new FileInfo(Path.Combine(RootPath, fileName)).Length);
    }

    public void Delete(string fileName)
    {
        try
        {
            Find(fileName)?.Delete();
        }
        catch (IOException)
        {
            // plik może być chwilowo używany – rekord w bazie i tak jest usunięty
        }
    }
}
