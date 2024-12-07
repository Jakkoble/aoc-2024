using Microsoft.VisualBasic;

class Calculator
{
    public List<Calculation> Calculations = [];

    public bool AddCalculation(string data)
    {
        string[] splittedData = data.Split(": ");
        if (splittedData.Length != 2) return false;
        if (!long.TryParse(splittedData[0], out var result)) return false;
        long[] numbers;
        try
        {
            numbers = splittedData[1].Split(' ').Select(long.Parse).ToArray();
        }
        catch
        {
            return false;
        }

        Calculations.Add(new Calculation(result, numbers));
        return true;
    }

    public bool CheckCalculation(Calculation calculation, bool withConcate = false)
    {
        List<Operation[]> operations = [];
        GenerateCombinations(calculation.Numbers, [], operations, withConcate);

        foreach (Operation[] ops in operations)
        {
            List<long> numbers = [.. calculation.Numbers];
            for (int i = 0; i < ops.Length; i++)
            {
                long result = 0;
                switch (ops[i])
                {
                    case Operation.ADD:
                        result = numbers[0] + numbers[1];
                        break;
                    case Operation.MULTIPLY:
                        result = numbers[0] * numbers[1];
                        break;
                    case Operation.CONCATE:
                        result = long.Parse($"{numbers[0]}{numbers[1]}");
                        break;
                }
                numbers.RemoveAt(0);
                numbers.RemoveAt(0);

                numbers.Insert(0, result);
            }
            if (numbers.First() == calculation.Result) return true;
        }
        return false;
    }

    private void GenerateCombinations(long[] numbers, List<Operation> current, List<Operation[]> operations, bool withConcate)
    {
        if (current.Count == numbers.Length - 1)
        {
            operations.Add([.. current]);
            return;
        }

        List<Operation> ops = [Operation.ADD, Operation.MULTIPLY];
        if (withConcate) ops.Add(Operation.CONCATE);
        foreach (Operation operation in ops)
        {
            List<Operation> newCurrent = [.. current];
            newCurrent.Add(operation);
            GenerateCombinations(numbers, newCurrent, operations, withConcate);
        }
    }
}

record class Calculation(long Result, in long[] Numbers);

enum Operation
{
    ADD,
    MULTIPLY,
    CONCATE
}