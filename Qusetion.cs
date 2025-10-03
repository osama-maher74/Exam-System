using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    public abstract class Question
    {

        public string Body { get; set; }
        public string Header{ get; set; }
        public int  Marks{ get; set; }
        public AnswerList Answer { get; set; }

        public Question(string body, int marks)
        {
            Body = body;
            Marks = marks;
            Header = "Question";
            Answer = new AnswerList();
        }

        public Question(string header, string body, int marks) : this(body, marks)
        {
            Header = header;
        }

        public abstract void Display();

        public override string ToString()
        {
            return $"Type: {this.GetType().Name}, Body: \"{Body}\", Marks: {Marks}";
        }


    }
}
