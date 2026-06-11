using System.Security.Cryptography;
using DocuExplorerWeb.Models;
using DocuExplorerWeb.Services.Interfaces;

namespace DocuExplorerWeb.Services;

public class ArchivoStorageService : IArchivoStorageService
{
    private readonly string _basePath;
    private readonly long _maxBytes;
    private readonly HashSet<string> _allowedExtensions;

    public ArchivoStorageService(IWebHostEnvironment environment, IConfiguration configuration)
    {
        var configuredPath = configuration["FileStorage:BasePath"] ?? "Storage/Documents";
        _basePath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, configuredPath));
        _maxBytes = configuration.GetValue<long>("FileStorage:MaxFileSizeMB", 20) * 1024 * 1024;
        _allowedExtensions = configuration.GetSection("FileStorage:AllowedExtensions")
            .Get<string[]>()?.Select(x => x.ToLowerInvariant()).ToHashSet()
            ?? [".txt", ".pdf", ".docx"];
        Directory.CreateDirectory(_basePath);
    }

    public async Task<ArchivoGuardado> GuardarAsync(IFormFile archivo, TipoDocumento tipo)
    {
        if (archivo.Length <= 0)
            throw new InvalidOperationException("El archivo está vacío.");
        if (archivo.Length > _maxBytes)
            throw new InvalidOperationException($"El archivo supera el máximo permitido de {_maxBytes / 1024 / 1024} MB.");

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (!_allowedExtensions.Contains(extension) || extension != tipo.Extension.ToLowerInvariant())
            throw new InvalidOperationException("La extensión del archivo no está permitida.");
        if (!string.Equals(archivo.ContentType, tipo.MimeType, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(archivo.ContentType, "application/octet-stream", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("El tipo MIME no coincide con el tipo de documento registrado.");

        var nombreGuardado = $"{Guid.NewGuid():N}{extension}";
        var rutaCompleta = Path.GetFullPath(Path.Combine(_basePath, nombreGuardado));
        if (!rutaCompleta.StartsWith(_basePath, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("La ruta de almacenamiento no es válida.");

        await using (var salida = new FileStream(rutaCompleta, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await archivo.CopyToAsync(salida);
        }

        string hash;
        await using (var lectura = File.OpenRead(rutaCompleta))
        {
            hash = Convert.ToHexString(await SHA256.HashDataAsync(lectura));
        }

        string? contenido = null;
        if (extension == ".txt")
        {
            contenido = await File.ReadAllTextAsync(rutaCompleta);
        }

        return new ArchivoGuardado(
            Path.Combine("Storage", "Documents", nombreGuardado).Replace('\\', '/'),
            nombreGuardado, extension, archivo.Length, hash, contenido);
    }

    public Task<Stream> AbrirLecturaAsync(string rutaRelativa)
    {
        var nombre = Path.GetFileName(rutaRelativa);
        var rutaCompleta = Path.GetFullPath(Path.Combine(_basePath, nombre));
        if (!rutaCompleta.StartsWith(_basePath, StringComparison.OrdinalIgnoreCase) || !File.Exists(rutaCompleta))
            throw new FileNotFoundException("El archivo físico no existe.");
        return Task.FromResult<Stream>(File.OpenRead(rutaCompleta));
    }

    public Task EliminarAsync(string rutaRelativa)
    {
        var nombre = Path.GetFileName(rutaRelativa);
        var rutaCompleta = Path.GetFullPath(Path.Combine(_basePath, nombre));
        if (rutaCompleta.StartsWith(_basePath, StringComparison.OrdinalIgnoreCase) && File.Exists(rutaCompleta))
            File.Delete(rutaCompleta);
        return Task.CompletedTask;
    }
}
