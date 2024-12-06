using var reader = new StreamReader("input.txt");
int safeReports = 0;
string? line;
while ((line = reader.ReadLine()) != null)
{
    var levels = line.Split(" ").ToList().Select(int.Parse).ToList();
    if (isSafe(levels)) safeReports++;
}

Console.WriteLine($"Safe Reports: {safeReports}");

int newSafeReports = 0;
reader.DiscardBufferedData();
reader.BaseStream.Seek(0, SeekOrigin.Begin);

while ((line = reader.ReadLine()) != null)
{
    var levels = line.Split(" ").ToList().Select(int.Parse).ToList();
    if (isSafe(levels)) newSafeReports++;
    else
    {
        for (int i = 0; i < levels.Count; i++)
        {
            var newLevels = new List<int>(levels);
            newLevels.RemoveAt(i);
            if (isSafe(newLevels))
            {
                newSafeReports++;
                break;
            }
        }
    }
}

Console.WriteLine($"New Safe Reports: {newSafeReports}");

bool isSafe(List<int> levels)
{
    var increasingLevels = levels.OrderBy(level => level);
    var decreasingLevels = levels.OrderByDescending(level => level);

    if (!levels.SequenceEqual(increasingLevels) && !levels.SequenceEqual(decreasingLevels)) return false;

    for (int i = 0; i < levels.Count - 1; i++)
    {
        var difference = Math.Abs(levels[i] - levels[i + 1]);
        if (difference < 1 || difference > 3) break;
        if (i == levels.Count - 2) return true;
    }
    return false;
}