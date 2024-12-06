using var reader = new StreamReader("input.txt");

var rules = new RuleBook();
List<int[]> updates = [];

string? line;
bool readRules = true;
while ((line = reader.ReadLine()) != null)
{
    if (line == "")
    {
        readRules = false;
        continue;
    }

    if (readRules) rules.AddRule(line.Split('|'));
    else updates.Add(line.Split(',').Select(int.Parse).ToArray());
}

List<int[]> validUpdates = [];
List<int[]> invalidUpdates = [];

for (int i = 0; i < updates.Count; i++)
{
    if (rules.IsValidUpdate(updates[i])) validUpdates.Add(updates[i]);
    else invalidUpdates.Add(updates[i]);
}

int sumOfMiddles = 0;
foreach (int[] update in validUpdates)
{
    sumOfMiddles += update[update.Length / 2];
}

Console.WriteLine($"Sum of Middles: {sumOfMiddles}");


// PART 2

int[][] correctedUpdates = new int[invalidUpdates.Count][];
for (int i = 0; i < invalidUpdates.Count; i++)
{
    correctedUpdates[i] = rules.CorrectUpdate(invalidUpdates[i]);
}

sumOfMiddles = 0;
foreach (int[] update in correctedUpdates)
{
    sumOfMiddles += update[update.Length / 2];
}

Console.WriteLine($"Sum of Middles (Corrected): {sumOfMiddles}");