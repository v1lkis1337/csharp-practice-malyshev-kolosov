using TournamentLab.Core.Storage;
using TournamentLab.Core.Domain;

internal sealed class JsonFileStore(string path) : ITournamentStore
{
    public string Load() => File.ReadAllText(path);

    public void Save(string snapshot)
    {
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, snapshot);
            File.Move(temporary, path, true);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    public static void Execute(bool save, bool replace, Action<ITournamentStore> operation)
    {
        Console.Write("Файл JSON (Enter — cup.json): ");
        if (Console.ReadLine() is not string input) return;
        try
        {
            var path = Path.GetFullPath(string.IsNullOrWhiteSpace(input) ? "cup.json" : input.Trim().Trim('"'));
            if (!string.Equals(Path.GetExtension(path), ".json", StringComparison.OrdinalIgnoreCase))
                throw new TournamentRuleException("Выберите файл с расширением .json.");
            if (save ? File.Exists(path) : replace)
            {
                Console.Write(save ? "Перезаписать файл (да)? " : "Заменить текущий турнир (да)? ");
                if (!string.Equals(Console.ReadLine()?.Trim(), "да", StringComparison.OrdinalIgnoreCase)) return;
            }
            operation(new JsonFileStore(path));
            Console.WriteLine((save ? "Сохранено в " : "Загружено из ") + path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException
                                  or NotSupportedException or TournamentRuleException)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }
    }
}
