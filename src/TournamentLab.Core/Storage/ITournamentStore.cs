namespace TournamentLab.Core.Storage;

public interface ITournamentStore
{
    // Реализация в App выбирает путь к файлу. В тестах можно хранить снимок в памяти.
    void Save(string snapshot);
    string Load();
}
