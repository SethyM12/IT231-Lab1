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
    
    public static void DoMath(int n1,  int n2)
    {
        Console.WriteLine(n1 * n2);
    }
}