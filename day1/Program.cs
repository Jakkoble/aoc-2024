using var reader = new StreamReader("input.txt");
var firstList = new List<int>();
var secondList = new List<int>();

string? line;
while ((line = reader.ReadLine()) != null)
{
    var numbers = line.Split("   ");
    for (int i = 0; i < numbers.Length; i++)
    {
        if (!int.TryParse(numbers[i], out int number))
        {
            Console.WriteLine($"{numbers[i]} is not a number!");
            return;
        }
        if (i == 0) firstList.Add(number);
        else secondList.Add(number);
    }
}

firstList.Sort();
secondList.Sort();

if (firstList.Count != secondList.Count)
{
    Console.WriteLine("The lists are not equally sized!");
    return;
}

int distance = 0;
for (int i = 0; i < firstList.Count; i++)
{
    distance += Math.Abs(firstList[i] - secondList[i]);
}

Console.WriteLine($"Total distance: {distance}");

// PART 2

int similarityScore = 0;
for (int i = 0; i < firstList.Count; i++)
{
    int number = firstList[i];
    similarityScore += number * secondList.FindAll((num) => num == number).Count;
}

Console.WriteLine($"Similarity score: {similarityScore}");