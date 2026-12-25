
static class ReportFile
{
    // Условие: README.md, пункт 3.
    public static List<string> Build(string[] lines)
    {
        List<string> report = new List<string>();
        for (int i = 0; i < lines.Length; i++)
        {
            try
            {
                report.Add(RowFormatter.FormatRow(lines[i]));
            }
            catch (FormatException e)
            {
                report.Add($"Строка {i + 1}: {e.Message}");
            }
        }
        return report;
    }

    // Условие: README.md, пункт 4.
    public static bool Save(string path, List<string> report)
    {
        try
        {
            File.WriteAllLines(path, report);   // старое содержимое заменяется
            return true;
        }
        catch (IOException)                     // в том числе нет папки
        {
            return false;
        }
        catch (UnauthorizedAccessException)     // нет прав на запись
        {
            return false;
        }
    }
}