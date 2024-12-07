var calculator = new Calculator();

foreach (string line in File.ReadAllLines("input.txt"))
{
    if (!calculator.AddCalculation(line))
    {
        Console.WriteLine("Invalid Data!");
        return;
    }
}

List<Calculation> validCalculations = [];
foreach (Calculation calculation in calculator.Calculations)
{
    if (calculator.CheckCalculation(calculation)) validCalculations.Add(calculation);
}

long sum = validCalculations.Sum(calc => calc.Result);
Console.WriteLine($"Sum of Valid Results: {sum}");

// PART 2

validCalculations.Clear();
foreach (Calculation calculation in calculator.Calculations)
{
    if (calculator.CheckCalculation(calculation, true)) validCalculations.Add(calculation);
}

sum = validCalculations.Sum(calc => calc.Result);
Console.WriteLine($"Sum of Valid Results with Concate: {sum}");