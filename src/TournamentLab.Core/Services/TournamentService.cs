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
}
