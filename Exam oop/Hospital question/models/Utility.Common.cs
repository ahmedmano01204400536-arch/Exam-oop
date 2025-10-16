using System;
using System.Threading;

namespace Exam_oop.Hospital_question.Utilities;


/// Contains common helper methods used across the hospital system
public static partial class Utility
{
    private static int counter = 1000;

    public static string GenerateId(string prefix)
    {
        int newId = Interlocked.Increment(ref counter);
        return $"{prefix}-{newId}";
    }

    
    public static string FormatCurrency(decimal amount)
    {
        return $"EGP {amount:F2}";
    }

    public static void PrintSeparator(char symbol = '-', int length = 40)
    {
        Console.WriteLine(new string(symbol, length));
    }

    public static void Title(string message)
    {
        PrintSeparator('=');
        Console.WriteLine($"*** {message.ToUpper()} ***");
        PrintSeparator('=');
    }

    
    public static void RecordAction(string message)
    {
        LogAction($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
    }

    
    static partial void LogAction(string message);
}
