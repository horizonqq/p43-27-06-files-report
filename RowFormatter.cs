static class RowFormatter
{
    // Условие: README.md, пункт 2.
    public static string FormatRow(string line)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 5)
            throw new FormatException($"полей {parts.Length}, а нужно 5");

        int sum = 0;
        for (int i = 2; i < 5; i++)
            sum += ScoreParser.ParseScore(parts[i]);

        int average = (int)Math.Round(sum / 3.0);
        return $"Команда {parts[0]} ({parts[1]}): {average}";
    }
}