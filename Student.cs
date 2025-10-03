using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }

        public Student(int id, string name)
        {
            StudentId = id;
            Name = name;
        }

        public void ReceiveNotification(object sender, ExamEventArgs e)
        {
            
            Console.WriteLine($"-- Notification for Student: {Name} --");
            Console.WriteLine($"The exam for '{e.ExamSubject.SubjectName}' is starting now at {e.StartTime:HH:mm:ss}!");
            Console.WriteLine("------------------------------------------");
           
        }
    }
}
