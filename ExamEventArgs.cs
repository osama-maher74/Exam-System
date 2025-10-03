using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    public enum ExamMode
    {
        Queued,   
        Starting,
        Finished  
    }

    public delegate void ExamStartingHandler(object sender, ExamEventArgs e);
   
    public class ExamEventArgs : EventArgs
    {
        public Subject ExamSubject { get; }
        public DateTime StartTime { get; }

        public ExamEventArgs(Subject subject)
        {
            ExamSubject = subject;
            StartTime = DateTime.Now;
        }
    }

}

