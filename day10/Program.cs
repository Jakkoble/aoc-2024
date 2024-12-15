string[] lines = File.ReadAllLines("input.txt");

byte[,] map = new byte[lines.Length, lines[0].Length];
List<Trailhead> heads = [];
for (int i = 0; i < lines.Length; i++)
{
    string line = lines[i];
    for (int j = 0; j < line.Length; j++)
    {
        byte height = byte.Parse(line[j].ToString());
        map[i, j] = height;
        if (height == 0) heads.Add(new Trailhead(i, j));
    }
}


int totalScore = heads.Select(head => head.CountPossiblePeaks(map)).Aggregate(0, (prev, next) => prev + next);
Console.WriteLine($"Total Score: {totalScore}");

// PART 2

totalScore = heads.Select(head => head.CalculateScore(map)).Aggregate(0, (prev, next) => prev + next);
Console.WriteLine($"Total total Score: {totalScore}");
