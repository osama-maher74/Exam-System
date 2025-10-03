using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    internal class QustionList : List<Question>
    {
       private readonly string _logFilePath;
    public QustionList(string logFilePath)
    {
        _logFilePath = logFilePath;


        var logDirectory = Path.GetDirectoryName(logFilePath);
        if (!Directory.Exists(logDirectory))
        {
            Directory.CreateDirectory(logDirectory);
        }
    }
    public new void Add(Question question)
    {
        
        base.Add(question);

        try
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] - ADDED - {question.ToString()}";

            File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
        }
        catch (Exception ex)
        {
            
            Console.WriteLine($"Error logging to file: {ex.Message}");
        }
    }
}
}
