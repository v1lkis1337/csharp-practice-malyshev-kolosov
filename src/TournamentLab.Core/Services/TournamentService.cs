using System.Text.Json;
using TournamentLab.Core.Storage;
using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;

namespace TournamentLab.Core.Services;

public sealed class TournamentService
{
    public Tournament? Current { get; private set; }

    public Tournament Create(string name, TournamentFormat format)
    {
        if (Current is { Stage: not Stage.Finished })
            throw new TournamentRuleException("Уже есть активный турнир.");

        return Current = new Tournament(name, format);
    }

    private static readonly JsonSerializerOptions Options = new()
    {
        AllowDuplicateProperties = false,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        WriteIndented = true
    };

    public void Save(ITournamentStore store)
    {
        var cup = Current ?? throw new TournamentRuleException("Нет турнира для сохранения.");
        store.Save(JsonSerializer.Serialize(cup.Capture(), Options));
    }

    public Tournament Load(ITournamentStore store)
    {
        try
        {
            var data = JsonSerializer.Deserialize<Snapshot>(store.Load(), Options);
            if (data is null || data.Players.Any(p => p is null) ||
                data.Rounds.Any(r => r is null || r.Matches.Any(m => m is null)))
                throw new JsonException();
            return Current = Tournament.Restore(data);
        }
        catch (JsonException)
        {
            throw new TournamentRuleException("Не удалось прочитать JSON. Проверьте формат и целостность файла.");
        }
    }
}
