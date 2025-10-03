using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    public class StartExam 
    {
        public static void TakeExam()
        {

            Subject subject = new Subject(001, "C#-D/Ayman Lotfy ");

            subject.EnrolledStudents.Add(new Student(1, "Osama Maher"));
            subject.EnrolledStudents.Add(new Student(2, "Abdallah Anwar"));

            //------
            QustionList QBank = new QustionList("Logs/QuestionCreationLog.txt");

            QBank.Add(new ChooseOneQuestion(
                "What keyword is used to inherit from a class in C#?",
                10,
                new AnswerList {
                    new Answer(":", true),
                    new Answer("inherits", false),
                    new Answer("extends", false)
                }
            ));

            QBank.Add(new TrueOrFulse(
                "An abstract class can be instantiated directly.",
                5,
              
                new AnswerList {
                    new Answer("True", false),
                    new Answer("False", true)
                }
            ));

            QBank.Add(new ChooseAllQuestion(
                "Which of the following are access modifiers in C#?",
                15,
                new AnswerList {
                    new Answer("public", true),
                    new Answer("static", false),
                    new Answer("private", true),
                    new Answer("void", false)
                }
            ));
            //--------------

            FinalExam finalExam = new FinalExam(subject, TimeSpan.FromMinutes(60));
            finalExam.Questions = QBank.ToList();

            PracticeExam practiceExam = new PracticeExam(subject, TimeSpan.FromMinutes(30));
            practiceExam.Questions = new List<Question> { QBank[1], QBank[0] };


            Console.Clear();
            Console.WriteLine("Welcome to the Interactive Examination System!");
            Console.WriteLine("=============================================");
            Console.WriteLine("Please choose the type of exam you want to start:");
            Console.WriteLine($"  1. Practice Exam ({practiceExam.NumberOfQuestions} questions)");
            Console.WriteLine($"  2. Final Exam ({finalExam.NumberOfQuestions} questions)");
            Console.Write("Enter your choice (1 or 2): ");


            string? choice = Console.ReadLine();

            Exam? examToTake = choice switch
            {
                "1" => practiceExam,
                "2" => finalExam,
                _ => null
            };


            if (examToTake != null)
            {
                
                Console.Clear();
                Console.WriteLine("--- Activating Notification System ---");
                subject.SubscribeToExamNotifications(examToTake);
                examToTake.Start(); 

                Console.WriteLine("\n--- Press any key to start the exam now... ---");
                Console.ReadKey();

                //--
                TakeInteractiveExam(examToTake);

                Console.Clear();
                Console.WriteLine("*************************************");
                Console.WriteLine("* Exam Finished           *");
                Console.WriteLine("*************************************\n");
                examToTake.ShowResult();
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }

            Console.WriteLine("\n\nProgram finished. Press any key to exit.");
            Console.ReadKey();




        }
        public static void TakeInteractiveExam(Exam exam)
        {
            Console.Clear();
            Console.WriteLine($"Starting the exam for subject '{exam.ExamSubject.SubjectName}'...\n");

            foreach (var question in exam.Questions)
            {
                Console.WriteLine("==================================================");
                question.Display();
                Console.WriteLine("--------------------------------------------------");

                int answerNumber;
                while (true)
                {
                    
                    if (question is ChooseAllQuestion)
                    {
                        Console.Write($"Enter the number for ONE of your chosen answers (1-{question.Answer.Count}): ");
                    }
                    else
                    {
                        Console.Write($"Enter your answer number (1-{question.Answer.Count}): ");
                    }

                    if (int.TryParse(Console.ReadLine(), out answerNumber) && answerNumber >= 1 && answerNumber <= question.Answer.Count)
                    {
                        break;
                    }
                    Console.WriteLine("!! Invalid input. Please try again.");
                }

                Answer selectedAnswer = question.Answer[answerNumber - 1];
                exam.StudentAnswers[question] = selectedAnswer;
                Console.WriteLine("-> Your answer has been recorded.\n");
                Console.Clear();
             
            }
        }



    }
}
