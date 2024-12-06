using System.Text;

string[] lines = File.ReadLines("input.txt").ToArray();
char[,] map = new char[lines.Length, lines[0].Length];

(int, int) startPosition = (0, 0);

for (int i = 0; i < lines.Length; i++)
{
    string line = lines[i];
    for (int j = 0; j < line.Length; j++)
    {
        if (line[j] == '^')
        {
            map[i, j] = 'X';
            startPosition = (i, j);
        }
        else map[i, j] = line[j];
    }
}

WalkUntilEnd(startPosition, map, out var visitedFields);

Console.WriteLine($"Visited Positions: {visitedFields}"); // 5177

// returns true, when beeing in a infinity loop
bool WalkUntilEnd((int, int) currentPosition, char[,] startMap, out int visitedFields)
{
    char[,] map = (char[,])startMap.Clone();
    Direction direction = Direction.TOP;

    int visitedPositions = 1;

    int alreadyVisited = 0; // Loop Counter
    bool isLooped = false;

    // Run while no loop is detected and the end has not been reached yet
    while (!isLooped && !NextField(ref currentPosition, direction, out var nextPosition))
    {
        int nextX = nextPosition.Item1;
        int nextY = nextPosition.Item2;

        char nextField = map[nextX, nextY];
        // If next field has already been visited check for a loop, otherwise reset loop counter;
        if (nextField != '.')
        {
            if (++alreadyVisited > 100)
            {
                isLooped = true;
                break;
            }
        }
        else if (alreadyVisited > 0) alreadyVisited = 0;

        // Check if the next field is an obstacle
        if (nextField == '#')
        {
            direction = NextDirection(direction);
            continue;
        }

        currentPosition = nextPosition;

        if (nextField == 'X') continue;
        map[nextX, nextY] = 'X';

        visitedPositions++;
        // PrintMap(map);
    }

    visitedFields = visitedPositions;
    return isLooped;
}

// Returns true, when the end of the map is reached
bool NextField(ref (int, int) position, Direction direction, out (int, int) newPosition)
{
    switch (direction)
    {
        case Direction.TOP:
            int newLine = position.Item1 - 1;
            if (newLine < 0)
            {
                newPosition = position;
                return true;
            }
            newPosition = (newLine, position.Item2);
            break;
        case Direction.RIGHT:
            int newColumn = position.Item2 + 1;
            if (newColumn > lines[0].Length - 1)
            {
                newPosition = position;
                return true;
            }
            newPosition = (position.Item1, newColumn);
            break;
        case Direction.BOTTOM:
            newLine = position.Item1 + 1;
            if (newLine > lines.Length - 1)
            {
                newPosition = position;
                return true;
            }
            newPosition = (newLine, position.Item2);
            break;
        case Direction.LEFT:
            newColumn = position.Item2 - 1;
            if (newColumn < 0)
            {
                newPosition = position;
                return true;
            }
            newPosition = (position.Item1, newColumn);
            break;
        default:
            newPosition = position;
            break;
    }
    return false;
}

Direction NextDirection(Direction direction)
{
    return direction switch
    {
        Direction.TOP => Direction.RIGHT,
        Direction.RIGHT => Direction.BOTTOM,
        Direction.BOTTOM => Direction.LEFT,
        Direction.LEFT => Direction.TOP,
        _ => Direction.TOP,
    };
}

// PART 2

int possibleObstacles = 0;
for (int i = 0; i < map.GetLength(0); i++)
{
    for (int j = 0; j < map.GetLength(1); j++)
    {
        if (map[i, j] == '#') continue;
        map[i, j] = '#';
        if (WalkUntilEnd(startPosition, map, out var _)) possibleObstacles++;
        map[i, j] = '.';
    }
}

Console.WriteLine($"Possible Obstacles: {possibleObstacles}");

enum Direction
{
    TOP,
    RIGHT,
    BOTTOM,
    LEFT
}