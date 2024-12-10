using System.Diagnostics.Metrics;

class Frequency(in char name, in Coordinates sourceAntenna, in int distance)
{
    public readonly char Name = name;
    public readonly Coordinates SourceAntenna = sourceAntenna;
    public readonly int Distance = distance;

    public static void CalculateSignalStrength(char name, Coordinates antenna, List<Frequency>[,] map)
    {
        int maxSignalDistance = Math.Max(
            Math.Max(
                antenna.X,
                map.GetLength(1) - 1 - antenna.X),
            Math.Max(
                antenna.Y,
                map.GetLength(0) - 1 - antenna.Y));

        for (int distance = 1; distance <= maxSignalDistance + 1; distance++)
        {
            var coordinates = GetCoordinates(antenna, distance);
            foreach (Coordinates coordinate in coordinates)
            {
                if (coordinate.X < 0 || coordinate.X >= map.GetLength(1)) continue;
                if (coordinate.Y < 0 || coordinate.Y >= map.GetLength(0)) continue;
                if (map[coordinate.X, coordinate.Y] == null) map[coordinate.X, coordinate.Y] = [];
                map[coordinate.X, coordinate.Y].Add(new(name, antenna, distance));
            }
        }
    }

    public static int CountAntinodes(List<Frequency>[,] map)
    {
        List<List<Frequency>> frequenciesForFields = map.Cast<List<Frequency>>().ToList();
        List<FrequencyMatch> matches = [];

        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                List<Frequency> frequencies = map[i, j];
                foreach (Frequency frequency in frequencies)
                {
                    List<Frequency> foundMatches = frequencies.Where(freq => freq.Name == frequency.Name && freq.Distance == frequency.Distance * 2).ToList();
                    foundMatches.ForEach(freq => matches.Add(new(new Coordinates(i, j), frequency, freq)));
                }
            }
        }

        List<FrequencyMatch> antinodes = matches.Where(match => IsInline(match.Field, match.FirstFrequency.SourceAntenna, match.SecondFrequency.SourceAntenna)).ToList();
        return antinodes.DistinctBy(match => match.Field).Count();
    }

    private static Coordinates[] GetCoordinates(Coordinates antenna, int distance)
    {
        Coordinates[] fields = new Coordinates[(2 * distance + 1) * 4];
        Coordinates start = new(antenna.X - distance, antenna.Y - distance);

        int counter = 0;
        for (int i = 0; i < 2 * distance + 1; i++)
        {
            fields[counter++] = new(start.X, start.Y + i); // TOP
            fields[counter++] = new(start.X + i, start.Y); // LEFT
            fields[counter++] = new(start.X + i, start.Y + 2 * distance); // RIGHT
            fields[counter++] = new(start.X + 2 * distance, start.Y + i); // BOTTOM
        }
        return fields.Distinct().ToArray();
    }

    public static bool IsInline(Coordinates field, Coordinates firstAntenna, Coordinates secondAntenna)
    {
        Offset diffToFirstAntenna = new(firstAntenna.X - field.X, firstAntenna.Y - field.Y); // (2-0,5-6)=(2,-1)
        Offset diffToSecondAntenna = new(secondAntenna.X - field.X, secondAntenna.Y - field.Y); // (4-0,4-6)=(4,-2)

        return diffToFirstAntenna == 2 * diffToSecondAntenna || diffToSecondAntenna == 2 * diffToFirstAntenna;
    }
}

record class Coordinates(int X, int Y);

record class Offset(int X, int Y)
{
    public static bool operator <(Offset first, Offset second) => first.X + first.Y < second.X + second.Y;
    public static bool operator >(Offset first, Offset second) => second < first;
    public static Offset operator *(int factor, Offset number) => new(factor * number.X, factor * number.Y);
}

record class FrequencyMatch(Coordinates Field, Frequency FirstFrequency, Frequency SecondFrequency);