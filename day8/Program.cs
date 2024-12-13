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

List<Antenna> antennas = [];
for (int i = 0; i < fields.GetLength(0); i++)
{
    var line = lines[i];
    for (int j = 0; j < line.Length; j++)
    {
        char current = fields[i, j];
        if (current == '.') continue;
        antennas.Add(new(fields[i, j], new Coordinates(i, j)));
    }
}

List<Frequency>[,] map = new List<Frequency>[fields.GetLength(0), fields.GetLength(1)];
antennas.ForEach(antenna => Frequency.CalculateSignalStrength(antenna, map));

int antinodes = Frequency.CountAntinodes(map);
Console.WriteLine($"Amount of Antinodes: {antinodes}");

// PART 2

int antinodedIndepenendOfDistance = Frequency.CountAntinodesWithoutDistance(new char[fields.GetLength(0), fields.GetLength(1)], antennas);
Console.WriteLine($"Indepenend of Distance: {antinodedIndepenendOfDistance}");
