using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    public class Answer
    {
        public string AnswerTxt { get; set; }
        public bool IsCorrect { get; set; }
        public Answer(string answerText, bool isCorrect)
        {
            AnswerTxt = answerText;
            IsCorrect = isCorrect;
        }

        public override string ToString()
        {
            return AnswerTxt;
        }
    }
}
