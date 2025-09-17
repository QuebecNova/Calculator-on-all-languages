using System.Text;
class Calculator
{
    public static void Main()
    {
        Console.WriteLine("Calculator\n");

        while (true)
        {
            Console.WriteLine("Write your expression: ");

            string? expression = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(expression)) continue;

            expression = expression.Replace("\\-", "-");

            ParsedExpression pe = Parse(expression);

            if (pe.Invalid)
            {
                LogError();
                continue;
            }

            double result = Calculate(pe);

            Console.WriteLine($"{expression} = {result}\n");
        }
    }
    static void LogError()
    {
        Console.WriteLine("Invalid expression\n");
    }

    readonly static List<string> Operators = ["+", "-", "*", "/", "!", "^"];

    public record struct ParsedExpression(string Op, double Num1, double Num2, bool Invalid);

    public static ParsedExpression Parse(string expression)
    {
        int Op_index = -1;
        ParsedExpression pe = new ("\0", 0.0, 0.0, true);

        bool expectingOperator = false;

        for (int i = 0; i < expression.Length; i++)
        {
            char character = expression[i];

            if (!Operators.Contains(character.ToString()) && !char.IsWhiteSpace(character))
            {
                expectingOperator = true;
                continue;
            }

            if (Operators.Contains(character.ToString()))
            {
                if (character is '-' && !expectingOperator)
                {
                    expectingOperator = true;
                    continue;
                }

                Op_index = i;
                pe.Op = character.ToString();
                break;
            }
        }

        if (Op_index is -1 || pe.Op is null)
        {
            return pe;
        }

        try
        {
            pe.Num1 = double.Parse(expression[0..Op_index].Trim());
        }
        catch
        {
                return pe;
        }

        if (pe.Op is "!" && (pe.Num1 != (int)pe.Num1 || pe.Num1 < 0))
        {
            return pe;
        }

        if (pe.Op is not "!") {
            try
            {
                pe.Num2 = double.Parse(expression[(Op_index + 1)..].Trim());
            }
            catch
            {
                return pe;
            }
        }

        if (pe.Op is "/" && pe.Num2 is 0)
        {
            return pe;
        }

        pe.Invalid = false;
        return pe;
    }

    public static double Calculate(ParsedExpression pe)
    {
        static double Factorial(ParsedExpression pe)
        {
            if (pe.Num1 > 170)
            {
                return double.PositiveInfinity;
            }
            double result = 1.0;
            for (int i = (int)pe.Num1; i > 0; i--)
            {
                result *= i;
            }
            return result;
        }

        double result = pe.Op switch
        {
            "+" => pe.Num1 + pe.Num2,
            "-" => pe.Num1 - pe.Num2,
            "*" => pe.Num1 * pe.Num2,
            "/" => pe.Num1 / pe.Num2,
            "^" => Math.Pow(pe.Num1, pe.Num2),
            "!" => Factorial(pe),
            _ => 0.0
        };

        return result;
    }
}