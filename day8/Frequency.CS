using System.Diagnostics.Metrics;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.VisualBasic;

class Frequency(in char name, in Coordinates sourceAntenna, in int distance)
{
    public readonly char Name = name;
    public readonly Coordinates SourceAntenna = sourceAntenna;
    public readonly int Distance = distance;

    public static void CalculateSignalStrength(Antenna antenna, List<Frequency>[,] map)
    {
        int maxSignalDistance = Math.Max(
            Math.Max(
                antenna.Coordinates.X,
                map.GetLength(1) - 1 - antenna.Coordinates.X),
            Math.Max(
                antenna.Coordinates.Y,
                map.GetLength(0) - 1 - antenna.Coordinates.Y));

        for (int distance = 1; distance <= maxSignalDistance + 1; distance++)
        {
            var coordinates = GetCoordinates(antenna.Coordinates, distance);
            foreach (Coordinates coordinate in coordinates)
            {
                if (coordinate.X < 0 || coordinate.X >= map.GetLength(1)) continue;
                if (coordinate.Y < 0 || coordinate.Y >= map.GetLength(0)) continue;
                if (map[coordinate.X, coordinate.Y] == null) map[coordinate.X, coordinate.Y] = [];
                map[coordinate.X, coordinate.Y].Add(new(antenna.Name, antenna.Coordinates, distance));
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

        List<FrequencyMatch> antinodes = matches.Where(match => IsInline(new(match.Field, match.FirstFrequency.SourceAntenna, match.SecondFrequency.SourceAntenna))).ToList();
        return antinodes.DistinctBy(match => match.Field).Count();
    }

    public static int CountAntinodesWithoutDistance(char[,] map, List<Antenna> antennas)
    {
        List<(Antenna firstAntenna, Antenna secondAntenna)> antennaPairs = FindAntennaPairs(antennas);
        List<MatchingCoordinates> antinodes = [];

        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                foreach (var (firstAntenna, secondAntenna) in antennaPairs)
                {
                    var coordinates = new MatchingCoordinates(new Coordinates(i, j), firstAntenna.Coordinates, secondAntenna.Coordinates);
                    if (!IsInlineIndepenendOfDistance(coordinates, map.GetLength(0))) continue;
                    if (antinodes.Any(antinode => antinode.Field == coordinates.Field)) continue;
                    antinodes.Add(coordinates);
                }
            }
        }
        RemoveDuplicates(antinodes);
        return antinodes.Count;
    }

    private static void RemoveDuplicates(List<MatchingCoordinates> antinodes)
    {
        while (HasDuplicates(antinodes))
        {
            var duplicate = antinodes.Where(antinode => HasDuplicate(antinode, antinodes)).First();
            antinodes.Remove(duplicate);
        }
    }

    private static bool HasDuplicates(List<MatchingCoordinates> antinodes)
    {
        foreach (var antinode in antinodes)
        {
            foreach (var otherAntinode in antinodes)
            {
                if (antinode.Field == otherAntinode.Field && antinode != otherAntinode) return true;
            }
        }
        return false;
    }

    private static bool HasDuplicate(MatchingCoordinates element, List<MatchingCoordinates> antinodes)
    {
        return antinodes.Any(antinode => element.Field == antinode.Field && element != antinode);
    }

    private static List<(Antenna, Antenna)> FindAntennaPairs(List<Antenna> antennas)
    {
        List<(Antenna, Antenna)> pairs = [];
        for (int i = 0; i < antennas.Count; i++)
        {
            Antenna currentAntenna = antennas[i];
            for (int j = 0; j < antennas.Count; j++)
            {
                if (j == i) continue;
                if (currentAntenna.Name != antennas[j].Name) continue;
                if (pairs.Contains((antennas[j], currentAntenna))) continue;
                pairs.Add((currentAntenna, antennas[j]));
            }
        }
        return pairs;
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

    private static bool IsInline(MatchingCoordinates coordinates)
    {
        (Coordinates field, Coordinates firstAntenna, Coordinates secondAntenna) = coordinates;
        Offset diffToFirstAntenna = new(firstAntenna.X - field.X, firstAntenna.Y - field.Y);
        Offset diffToSecondAntenna = new(secondAntenna.X - field.X, secondAntenna.Y - field.Y);

        return diffToFirstAntenna == 2 * diffToSecondAntenna || diffToSecondAntenna == 2 * diffToFirstAntenna;
    }

    private static bool IsInlineIndepenendOfDistance(MatchingCoordinates coordinates, int maxLength)
    {
        (Coordinates field, Coordinates firstAntenna, Coordinates secondAntenna) = coordinates;
        Offset diffBetweenAntenna = new(firstAntenna.X - secondAntenna.X, firstAntenna.Y - secondAntenna.Y);
        Offset firstOffset = new(field.X - firstAntenna.X, field.Y - firstAntenna.Y);
        Offset secondOffset = new(field.X - secondAntenna.X, field.Y - secondAntenna.Y);
        for (int i = 0; i < maxLength; i++)
        {
            if (firstOffset == i * diffBetweenAntenna || firstOffset == -i * diffBetweenAntenna || secondOffset == i * diffBetweenAntenna || secondOffset == -i * diffBetweenAntenna) return true;
        }
        return false;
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
record class Antenna(char Name, Coordinates Coordinates);

record class MatchingCoordinates(Coordinates Field, Coordinates FirstAntenna, Coordinates SecondAntenna);