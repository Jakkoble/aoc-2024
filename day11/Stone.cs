public class Stone(in ulong number)
{
    private readonly ulong Number = number;
    public List<Stone> Transform()
    {
        List<Stone> response = [];
        switch (Number)
        {
            case 0:
                response.Add(new Stone(1));
                break;
            case var _ when Number.ToString().Length % 2 == 0: // Has even amount of digits
                string stringNumber = Number.ToString();
                int length = stringNumber.Length;
                response.Add(new Stone(ulong.Parse(stringNumber.Substring(0, length / 2))));
                response.Add(new Stone(ulong.Parse(stringNumber.Substring(length / 2, length / 2))));
                break;
            default:
                response.Add(new Stone(Number * 2024));
                break;
        }
        return response;
    }
}