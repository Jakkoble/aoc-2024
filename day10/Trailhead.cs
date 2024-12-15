public class Trailhead(int row, int column)
{
    private readonly List<Position> reachedPeaks = [];
    /// <summary>
    /// Counts the possible reachable peaks starting at trailhead
    /// </summary>
    /// <param name="map">The map of the island</param>
    /// <returns>Amount of different reached peaks</returns>
    public int CountPossiblePeaks(byte[,] map)
    {
        reachedPeaks.Clear();
        Position start = new Position(row, column);
        FindDirections(start, map).ForEach(direction => NextField(start, direction, map));
        return reachedPeaks.Count;
    }

    /// <summary>
    /// Count the amount of distinct hiking trails you can go starting on trailhead
    /// </summary>
    /// <param name="map">The map of the island</param>
    /// <returns>Amount of possible distinct hiking trails</returns>
    public int CalculateScore(byte[,] map)
    {
        reachedPeaks.Clear();
        Position start = new Position(row, column);
        FindDirections(start, map).ForEach(direction => NextField(start, direction, map, true));
        return reachedPeaks.Count;
    }

    /// <summary>
    /// Navigate to the next field in the given <paramref name="direction"/> 
    /// </summary>
    /// <param name="position">Current position of traveler</param>
    /// <param name="direction">The direction you want to move to</param>
    /// <param name="map">Full map of island</param>
    /// <param name="ignoreDuplicates">Optional: Whether or not duplicates should be possible</param>
    /// <returns>True if a mountain peak was reached (Height 9), otherwise false</returns>
    private void NextField(Position position, Direction direction, byte[,] map, bool ignoreDuplicates = false)
    {
        Position newPosition = direction switch
        {
            Direction.TOP => new Position(position.Row - 1, position.Column),
            Direction.RIGHT => new Position(position.Row, position.Column + 1),
            Direction.BOTTOM => new Position(position.Row + 1, position.Column),
            Direction.LEFT => new Position(position.Row, position.Column - 1),
            _ => new Position(position.Row, position.Column),
        };

        if (map[newPosition.Row, newPosition.Column] == 9)
        {
            if (reachedPeaks.Contains(newPosition))
            {
                if (ignoreDuplicates) reachedPeaks.Add(newPosition);
            }
            else reachedPeaks.Add(newPosition);
            return;
        }

        FindDirections(newPosition, map).ForEach(direction => NextField(newPosition, direction, map, ignoreDuplicates));
    }

    /// <summary>
    /// Find all possible directions (height increased by 1 and not out of map)
    /// </summary>
    /// <param name="position">The current position of the traveler</param>
    /// <param name="map">Full map of the island</param>
    /// <returns></returns>
    private List<Direction> FindDirections(Position position, byte[,] map)
    {
        List<Direction> directions = [];
        int nextHeight = map[position.Row, position.Column] + 1;
        if (position.Row - 1 >= 0 && map[position.Row - 1, position.Column] == nextHeight) directions.Add(Direction.TOP);
        if (position.Column + 1 < map.GetLength(0) && map[position.Row, position.Column + 1] == nextHeight) directions.Add(Direction.RIGHT);
        if (position.Row + 1 < map.GetLength(1) && map[position.Row + 1, position.Column] == nextHeight) directions.Add(Direction.BOTTOM);
        if (position.Column - 1 >= 0 && map[position.Row, position.Column - 1] == nextHeight) directions.Add(Direction.LEFT);
        return directions;
    }

    private enum Direction
    {
        TOP,
        RIGHT,
        BOTTOM,
        LEFT
    }
}

record class Position(int Row, int Column);