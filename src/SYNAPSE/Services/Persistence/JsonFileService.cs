using System.Text.Json;
using System.Text.Json.Serialization;

namespace SYNAPSE.Services.Persistence;

/// <summary>
/// Liest und schreibt JSON-Dateien. Die fachliche Validierung erfolgt im aufrufenden Service.
/// </summary>
public sealed class JsonFileService
{
  private static readonly JsonSerializerOptions Options = new()
  {
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    RespectRequiredConstructorParameters = true,
    RespectNullableAnnotations = true,
    AllowDuplicateProperties = false,
    Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
  };

  /// <summary>Lädt ein JSON-Dokument. Ungültige Inhalte führen zu einer InvalidDataException.</summary>
  public async Task<T> LoadAsync<T>(string filePath, CancellationToken cancellationToken = default) where T : notnull
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

    cancellationToken.ThrowIfCancellationRequested();

    await using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, 16384, FileOptions.Asynchronous | FileOptions.SequentialScan);

    try
    {
      var result = await JsonSerializer.DeserializeAsync<T>(stream, Options, cancellationToken).ConfigureAwait(false);

      return result ?? throw new InvalidDataException($"Die Datei «{filePath}» enthält nur null.");
    }
    catch(JsonException ex)
    {
      throw new InvalidDataException($"Ungültiges JSON in «{filePath}». {ex.Message}", ex);
    }
  }

  /// <summary>
  /// Schreibt zuerst in eine temporäre Datei im Zielordner. Erst nach erfolgreichem
  /// Schliessen wird die Zieldatei ersetzt. Bei parallelen Änderungen gewinnt der letzte Schreibvorgang.
  /// </summary>
  public async Task SaveAsync<T>(string filePath, T data, CancellationToken cancellationToken = default) where T : notnull
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
    ArgumentNullException.ThrowIfNull(data);

    cancellationToken.ThrowIfCancellationRequested();

    var target = Path.GetFullPath(filePath);
    var directory = Path.GetDirectoryName(target);

    if(directory is null || Path.EndsInDirectorySeparator(target))
      throw new ArgumentException("Ein Dateiname ist erforderlich.", nameof(filePath));

    Directory.CreateDirectory(directory);

    var temporary = Path.Combine(directory, $".{Guid.NewGuid():N}.tmp");
    var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 16384, FileOptions.Asynchronous);

    try
    {
      await using(stream.ConfigureAwait(false))
      {
        await JsonSerializer.SerializeAsync(stream, data, Options, cancellationToken).ConfigureAwait(false);
      }

      cancellationToken.ThrowIfCancellationRequested();

      File.Move(temporary, target, overwrite: true);
    }
    catch
    {
      // Ein Fehler beim Aufräumen darf die ursprüngliche Ausnahme nicht verdecken.
      try
      {
        File.Delete(temporary);
      }
      catch(IOException) { }
      catch(UnauthorizedAccessException) { }

      throw;
    }
  }
}
