public class Garden
{
    private readonly List<Region> regions;
    public List<Region> Regions { get => [.. regions]; }

    public Garden(char[,] map)
    {
        List<Region> foundRegions = [];
        for (int row = 0; row < map.GetLength(0); row++)
        {
            for (int column = 0; column < map.GetLength(1); column++)
            {
                var plot = new Plot(row, column);
                if (foundRegions.Any(region => region.Plots.Contains(plot))) continue;
                foundRegions.Add(FindRegion(row, column, map));
            }
        }
        regions = foundRegions;
    }

    private Region FindRegion(int row, int column, char[,] map)
    {
        List<Plot> plots = [new(row, column)];
        int perimeter = 0;
        FindNeighbours(plots[0], map, ref perimeter, plots);
        return new Region(plots, perimeter);
    }

    private static void FindNeighbours(Plot start, char[,] map, ref int perimeter, List<Plot> plots)
    {
        List<Plot> foundNeighbours = [];
        (int row, int column) = start;
        int plant = map[row, column];

        // TOP CHECK
        if (row - 1 >= 0 && map[row - 1, column] == plant)
        {
            var plot = new Plot(row - 1, column);
            if (!plots.Contains(plot)) foundNeighbours.Add(plot);
            else perimeter--;
        }

        // RIGHT CHECK
        if (column + 1 < map.GetLength(1) && map[row, column + 1] == plant)
        {
            var plot = new Plot(row, column + 1);
            if (!plots.Contains(plot)) foundNeighbours.Add(plot);
            else perimeter--;
        }

        // BOTTOM CHECK
        if (row + 1 < map.GetLength(0) && map[row + 1, column] == plant)
        {
            var plot = new Plot(row + 1, column);
            if (!plots.Contains(plot)) foundNeighbours.Add(plot);
            else perimeter--;
        }

        // LEFT CHECK
        if (column - 1 >= 0 && map[row, column - 1] == plant)
        {
            var plot = new Plot(row, column - 1);
            if (!plots.Contains(plot)) foundNeighbours.Add(plot);
            else perimeter--;
        }

        perimeter += 4 - foundNeighbours.Count;
        plots.AddRange(foundNeighbours);

        foreach (Plot foundPlot in foundNeighbours)
        {
            FindNeighbours(foundPlot, map, ref perimeter, plots);
        }
    }
}

public class Region(List<Plot> plots, int perimeter)
{
    public List<Plot> Plots { get => [.. plots]; }
    public int RegularFenchCosts { get; } = plots.Count * perimeter;
    public int SidedFenchCosts { get => plots.Count * CalculateAmountOfSides(); }

    private int CalculateAmountOfSides()
    {
        int sides = 0;
        // ALGORITHM TO COUNT THE AMOUNT OF SIDES OF A REGION
        // gehe über jedes element, wenn das nächste element nicht nur 1 row/column unterschied hat, erhöhe die anzahl der seiten um 1
        for (int i = 0; i < plots.Count; i++)
        {
            Plot plot = plots[i];
            if (i + 1 == plots.Count)
            {
                sides++;
                break;
            }
            Plot newPlot = plots[i + 1];
            int rowDiff = Math.Abs(plot.Row - newPlot.Row);
            int columnDiff = Math.Abs(plot.Column - newPlot.Column);
            if ((rowDiff == 1 && columnDiff == 0) || (rowDiff == 0 && columnDiff == 1)) continue;
            sides++;
        }
        return sides;
    }
}
public record class Plot(int Row, int Column);