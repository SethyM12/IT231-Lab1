namespace LabCode;

public static class Program
{
    public static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine()!);
        
        Console.Write("Enter another number: ");
        int number2 = int.Parse(Console.ReadLine()!);
        
        DoMath(number, number2);
    }
    
    public static void DoMath(int number1, int number2)
    {
        Console.WriteLine(number1 + number2);
        Console.WriteLine(number1 * number2);
    }
}