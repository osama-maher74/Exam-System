using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    internal class ChooseAllQuestion : Question
    {

        public ChooseAllQuestion(string body, int marks, AnswerList answers)
        : base("Choose One Answer", body, marks)
        {
            Answer = answers;
        }

        public override void Display()
        {
            Console.WriteLine($"{Header} ({Marks} Marks)");
            Console.WriteLine("--------------------------");
            Console.WriteLine(Body);
            Console.WriteLine();

            for (int i = 0; i < Answer.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Answer[i].AnswerTxt}");
            }
            Console.WriteLine("\n");


        }


    }
}
