using System.Globalization;
using Microsoft.VisualBasic.FileIO;
using TournamentLab.Core.Domain;

namespace TournamentLab.Core.Storage;

public static class CsvImporter
{
    public static int Import(Tournament tournament, string csv)
    {
        using var reader = new StringReader(csv.TrimStart('\uFEFF'));
        if (!string.Equals(reader.ReadLine()?.Trim(), "nickname,rating", StringComparison.OrdinalIgnoreCase))
            throw new TournamentRuleException("Строка 1: нужен заголовок nickname,rating.");

        return tournament.RegisterBatch(ReadRows(reader), firstLine: 2).Count;
    }

    private static IEnumerable<(string, int)> ReadRows(StringReader reader)
    {
        int number = 1;
        while (reader.ReadLine() is { } line)
        {
            number++;
            // Одна физическая строка — один игрок. Запятые в кавычках допустимы.
            using var parser = new TextFieldParser(new StringReader(line));
            parser.SetDelimiters(",");
            string[]? fields;
            try
            {
                fields = parser.ReadFields();
            }
            catch (MalformedLineException)
            {
                throw new TournamentRuleException($"Строка {number}: проверьте кавычки.");
            }

            if (fields is not [var name, var value])
                throw new TournamentRuleException($"Строка {number}: ожидаются два поля.");
            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int rating))
                throw new TournamentRuleException($"Строка {number}: нужен целый рейтинг.");
            yield return (name, rating);
        }
    }
}
