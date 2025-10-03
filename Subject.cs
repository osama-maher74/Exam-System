using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public List<Student> EnrolledStudents { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
            EnrolledStudents = new List<Student>();
        }
        public void SubscribeToExamNotifications(Exam exam)
        {
           
       
   
            Console.WriteLine($"[System] Subject '{SubjectName}' is now listening for notifications for exam ID: {exam.GetHashCode()}.");
           
        }
        private void NotifyAllStudents(object sender, ExamEventArgs e)
        {
            
            Console.WriteLine($"\n!!! ATTENTION: Firing notifications for subject '{SubjectName}' !!!");
        
            foreach (var student in EnrolledStudents)
            {
                student.ReceiveNotification(sender, e);
            }
        }



    }
}
