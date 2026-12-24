using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Results;

namespace TournamentLab.Tests.Unit;

public sealed class RoundTests
{
    private readonly Tournament cup = new("Cup", TournamentFormat.RoundRobin);
    private readonly Guid id;

    public RoundTests()
    {
        cup.Register("A", 1500);
        cup.Register("B", 1500);
        id = cup.StartRound().Matches.Single().Id;
    }

    [Fact]
    public void Registration_ClosesAfterStart() =>
        Assert.Throws<TournamentRuleException>(() => cup.Register("C", 1500));

    [Fact]
    public void StartRound_DoesNotSkipPendingMatch()
    {
        Assert.Throws<TournamentRuleException>(() => cup.StartRound());
        Assert.Single(cup.Rounds);
    }

    [Fact]
    public void Record_RejectsMissingMatch() =>
        Assert.Throws<TournamentRuleException>(() => cup.RecordResult(Guid.Empty, "1:0"));

    [Fact]
    public void Correct_RequiresPlayedMatch() =>
        Assert.Throws<TournamentRuleException>(() => cup.CorrectResult(id, "1:0"));

    [Fact]
    public void Record_DoesNotOverwriteScore()
    {
        cup.RecordResult(id, "1:0");
        Assert.Throws<TournamentRuleException>(() => cup.RecordResult(id, "0:1"));
        Assert.Equal(Outcome.SideAWins, cup.Rounds[0].Matches[0].Result);
    }

    [Fact]
    public void FinalResult_EndsTournament()
    {
        cup.RecordResult(id, "=");
        Assert.Equal(Stage.Finished, cup.Stage);
        Assert.Throws<TournamentRuleException>(() => cup.StartRound());
    }

    [Fact]
    public void Correct_LeavesOldSnapshotUnchanged()
    {
        cup.RecordResult(id, "0:1");
        var before = cup.Rounds;
        cup.CorrectResult(id, "=");
        Assert.Equal(Outcome.SideBWins, before[0].Matches[0].Result);
        Assert.Equal(Outcome.Draw, cup.Rounds[0].Matches[0].Result);
        Assert.Equal(Stage.Finished, cup.Stage);
    }

    [Theory]
    [InlineData("=")]
    [InlineData("0.5:0.5")]
    [InlineData("0,5:0,5")]
    public void Parse_RecognizesDraws(string value) =>
        Assert.Equal(Outcome.Draw, MatchScore.Parse(value));
}
