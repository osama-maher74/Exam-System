using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    public class PracticeExam : Exam
    {
        public PracticeExam(Subject subject, TimeSpan time) : base(subject, time) { }

        public override void ShowResult()
        {
            Console.WriteLine($"--- Practice Exam Result for: {ExamSubject.SubjectName} ---");
            Console.WriteLine("Reviewing your answers with corrections:\n");

            foreach (var entry in StudentAnswers)
            {
                Question question = entry.Key;
                Answer studentAnswer = entry.Value;
                Answer correctAnswer = question.Answer.FirstOrDefault(a => a.IsCorrect);

                question.Display();

                Console.WriteLine($"Your Answer: {studentAnswer?.AnswerTxt ?? "No Answer"}");

                if (studentAnswer != null && studentAnswer.IsCorrect)
                {
                    Console.WriteLine("Result: Correct! ");
                }
                else
                {
                    Console.WriteLine($"Result: Incorrect.  The correct answer is: {correctAnswer.AnswerTxt}");
                }
                Console.WriteLine("==================================================");
            }

            Console.WriteLine($"\nYour Final Score: {GradeExam()}");
        }
    }
}
