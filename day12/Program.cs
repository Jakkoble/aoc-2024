string[] lines = File.ReadAllLines("input.txt");
char[,] map = new char[lines.Length, lines[0].Length];

for (int i = 0; i < lines.Length; i++)
{
    string line = lines[i];
    for (int j = 0; j < line.Length; j++)
    {
        map[i, j] = line[j];
    }
}

var garden = new Garden(map);
int totalCosts = garden.Regions
    .Select(region => region.RegularFenchCosts)
    .Aggregate(0, (prev, next) => prev + next);

Console.WriteLine($"Total Costs: {totalCosts}");

// PART 2

totalCosts = garden.Regions
    .Select(region => region.SidedFenchCosts)
    .Aggregate(0, (prev, next) => prev + next);

Console.WriteLine($"Total Costs with Sides: {totalCosts}");