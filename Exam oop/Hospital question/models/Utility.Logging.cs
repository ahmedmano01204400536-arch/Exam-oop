using System;
using System.IO;

namespace Exam_oop.Hospital_question.Utilities;

/// Handles writing log actions to a text file.
public static partial class Utility
{
    static partial void LogAction(string message)
    {
        string logFile = "log.txt";

        try
        {
            if (!File.Exists(logFile))
            {
                File.Create(logFile).Close();
            }
            File.AppendAllText(logFile, message + Environment.NewLine);

        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Logging Error] {ex.Message}");
        }
    }
}
