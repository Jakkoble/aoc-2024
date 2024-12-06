using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;

string[] lines = File.ReadLines("input.txt").ToArray();
int matches = 0;

// Check the Lines
MatchStringArray(lines);

// Parse to Columns
string[] columns = new string[lines[0].Length];
for (int i = 0; i < lines[0].Length; i++)
{
    StringBuilder column = new StringBuilder();
    for (int j = 0; j < lines.Length; j++)
    {
        column.Append(lines[j][i]);
    }
    columns[i] = column.ToString();
}

// Check the Columns
MatchStringArray(columns);

List<string> diagonals = [];
for (int i = 0; i < lines.Length; i++)
{
    diagonals.Add(GetPositiveDiagonal(0, i));
    if (i != 0) diagonals.Add(GetPositiveDiagonal(i, 0));

    diagonals.Add(GetNegativeDiagnoal(0, i));
    if (i != 0) diagonals.Add(GetNegativeDiagnoal(i, lines[i].Length - 1));
}

// Check the diagonals
MatchStringArray([.. diagonals]);

Console.WriteLine($"Found matches: {matches}");

string GetPositiveDiagonal(int x, int y)
{
    var builder = new StringBuilder();
    for (int i = x, j = y; i < lines.Length && j < lines[y].Length; i++, j++)
    {
        builder.Append(lines[i][j]);
    }
    return builder.ToString();
}

string GetNegativeDiagnoal(int x, int y)
{
    var builder = new StringBuilder();
    for (int i = x, j = y; i < lines.Length && j >= 0; i++, j--)
    {
        builder.Append(lines[i][j]);
    }
    return builder.ToString();
}

void MatchStringArray(string[] content)
{
    foreach (string element in content)
    {
        matches += Regex.Matches(element, @"(?=(XMAS|SAMX))").Count;
    }
}

// PART 2

int foundMatches = 0;
for (int i = 1; i < lines.Length - 1; i++)
{
    for (int j = 1; j < lines[i].Length - 1; j++)
    {
        if (lines[i][j] != 'A') continue;
        if (CheckForMAS(i, j)) foundMatches++;
    }
}

Console.WriteLine($"Found X-MAS: {foundMatches}");

bool CheckForMAS(int i, int j)
{
    string first = $"{lines[i - 1][j - 1]}A{lines[i + 1][j + 1]}";
    string second = $"{lines[i - 1][j + 1]}A{lines[i + 1][j - 1]}";
    string[] possibleWords = ["MAS", "SAM"];
    return possibleWords.Contains(first) && possibleWords.Contains(second);
}
