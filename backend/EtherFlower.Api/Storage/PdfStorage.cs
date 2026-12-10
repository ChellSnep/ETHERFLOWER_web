using Microsoft.Extensions.Options;

namespace EtherFlower.Api.Storage;

public class StorageOptions
{
    /// <summary>Folder z plikami PDF, względem folderu projektu API.</summary>
    public string PdfPath { get; set; } = "../../storage/pdf";
}

public class PdfStorage(IOptions<StorageOptions> options, IWebHostEnvironment env)
{
    public string RootPath { get; } = Path.GetFullPath(Path.Combine(env.ContentRootPath, options.Value.PdfPath));

    /// <summary>Zwraca plik z folderu PDF albo null, gdy nie istnieje.</summary>
    public FileInfo? Find(string fileName)
    {
        // Path.GetFileName odcina ewentualne "..\..\" – nie wyjdziemy poza folder z PDF-ami.
        var file = new FileInfo(Path.Combine(RootPath, Path.GetFileName(fileName)));
        return file.Exists ? file : null;
    }
}
