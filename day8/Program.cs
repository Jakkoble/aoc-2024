string[] lines = File.ReadAllLines("input.txt");
char[,] fields = new char[lines.Length, lines[0].Length];
for (int i = 0; i < fields.GetLength(0); i++)
{
    var line = lines[i];
    for (int j = 0; j < line.Length; j++)
    {
        fields[i, j] = line[j];
    }
}

List<Coordinates> antennas = [];
for (int i = 0; i < fields.GetLength(0); i++)
{
    var line = lines[i];
    for (int j = 0; j < line.Length; j++)
    {
        char current = fields[i, j];
        if (current == '.') continue;
        antennas.Add(new Coordinates(i, j));
    }
}

List<Frequency>[,] map = new List<Frequency>[fields.GetLength(0), fields.GetLength(1)];
antennas.ForEach(antenna => Frequency.CalculateSignalStrength(fields[antenna.X, antenna.Y], antenna, map));

int antinodes = Frequency.CountAntinodes(map);
Console.WriteLine($"Amount of Antinodes: {antinodes}");

// List<(Coordinates field, Coordinates firstAntenna, Coordinates secondAntenna)> tests = [
//     (new(0, 6), new(2, 5), new(4, 4)),
//     (new(0, 11), new(1, 8), new(2, 5)),
//     (new(0, 7), new(1, 8), new(2, 5))
// ];

// tests.ForEach(test => Console.WriteLine($"IsInline: {Frequency.IsInline(test.field, test.firstAntenna, test.secondAntenna)}"));
