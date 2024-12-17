List<Stone> stones = File.ReadAllText("input.txt")
    .Split(" ")
    .Select(number => new Stone(ulong.Parse(number)))
    .ToList();

long amountOfBlinks = 75;
for (int i = 0; i < amountOfBlinks; i++)
{
    List<Stone> newStones = [];
    stones.ForEach(stone => newStones.AddRange(stone.Transform()));
    Console.WriteLine($"Round {i} done");
    stones = newStones;
}

Console.WriteLine($"Amount of Stones: {stones.Count}");