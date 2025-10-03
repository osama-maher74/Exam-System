using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    public class FinalExam :Exam  
    {


        public FinalExam(Subject subject, TimeSpan time) : base(subject, time) { }

        public override void ShowResult()
        {
            Console.WriteLine($"--- Final Exam Result for: {ExamSubject.SubjectName} ---");
            Console.WriteLine("Reviewing your submitted answers:\n");

            foreach (var entry in StudentAnswers)
            {
                Question question = entry.Key;
                Answer studentAnswer = entry.Value;

                question.Display();
                Console.WriteLine($"Your Submitted Answer: {studentAnswer?.AnswerTxt ?? "No Answer"}");
                Console.WriteLine("==================================================");
            }

            Console.WriteLine($"\nYour Final Score: {GradeExam()}");
        }


    }
}
