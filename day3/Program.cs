using System.Text.RegularExpressions;

int result = 0;
string input = File.ReadAllText("input.txt");

for (int i = 0; i < input.Length; i++)
{
    if (input[i] != 'm') continue;
    string sequence = input.Substring(i, 12);
    if (Regex.IsMatch(sequence, @"mul\([0-9]{1,3}\,[0-9]{1,3}\)"))
    {
        string trimmedSequence = sequence.Replace("mul(", "");
        int length = trimmedSequence.IndexOf(')');
        List<int> numbers = trimmedSequence[..length].Split(",").Select(int.Parse).ToList();
        result += numbers[0] * numbers[1];
    }
}

Console.WriteLine($"Result: {result}");

// PART 2

int newResult = 0;
bool isEnabled = true;
for (int i = 0; i < input.Length; i++)
{
    if (input[i] == 'd')
    {
        string command = input.Substring(i, 7);
        if (command.StartsWith("do()")) isEnabled = true;
        else if (command.StartsWith("don't()")) isEnabled = false;
    }
    if (!isEnabled || input[i] != 'm') continue;
    string sequence = input.Substring(i, 12);
    if (Regex.IsMatch(sequence, @"mul\([0-9]{1,3}\,[0-9]{1,3}\)"))
    {
        string trimmedSequence = sequence.Replace("mul(", "");
        int length = trimmedSequence.IndexOf(')');
        List<int> numbers = trimmedSequence[..length].Split(",").Select(int.Parse).ToList();
        newResult += numbers[0] * numbers[1];
    }
}

Console.WriteLine($"Result: {newResult}");