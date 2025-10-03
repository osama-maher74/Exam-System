using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    public abstract class Exam : ICloneable, IComparable<Exam>
    {

        public ExamMode Mode { get; private set; }

        public event ExamStartingHandler? ExamStarting;

        public TimeSpan Time { get; set; }
        public Subject ExamSubject { get; set; }
        public List<Question> Questions { get; set; }
        public Dictionary<Question, Answer> StudentAnswers { get; set; }

        public int NumberOfQuestions => Questions?.Count ?? 0;

        public Exam(Subject subject, TimeSpan time)
        {
            ExamSubject = subject;
            Time = time;
            StudentAnswers = new Dictionary<Question, Answer>();
            Questions = new List<Question>();
             Mode = ExamMode.Queued; 
        }
        protected virtual void OnExamStarting()
        {
            ExamStarting?.Invoke(this, new ExamEventArgs(this.ExamSubject));
        }
        public void Start()
        {
            Mode = ExamMode.Starting;

            Console.WriteLine($"\n[Action] Exam for '{ExamSubject.SubjectName}' is changing state to 'Starting'. Firing notification event...");
           
            OnExamStarting(); 
        }
        public virtual int GradeExam()
        {
            int totalMarks = 0;
            foreach (var entry in StudentAnswers)
            {
                Question question = entry.Key;
                Answer studentAnswer = entry.Value;
                Answer correctAnswer = question.Answer.FirstOrDefault(a => a.IsCorrect);
                if (studentAnswer != null && studentAnswer.Equals(correctAnswer))
                {
                    totalMarks += question.Marks;
                }
            }
            return totalMarks;
        }


        public abstract void ShowResult();



        public object Clone()
        {
            var clonedExam = (Exam)this.MemberwiseClone();

            clonedExam.Questions = new List<Question>(this.Questions); 

            clonedExam.StudentAnswers = new Dictionary<Question, Answer>(this.StudentAnswers);

            return clonedExam;
        }
        

     
        public int CompareTo(Exam? other)
        {
            if (other == null) return 1;
            return this.NumberOfQuestions.CompareTo(other.NumberOfQuestions);
        }

      
        public override string ToString()
        {
            return $"Exam for '{ExamSubject.SubjectName}' with {NumberOfQuestions} questions. Duration: {Time.TotalMinutes} minutes.";
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Exam other = (Exam)obj;
            return (ExamSubject.SubjectId == other.ExamSubject.SubjectId) && (NumberOfQuestions == other.NumberOfQuestions);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ExamSubject.SubjectId, NumberOfQuestions);
        }

    }
}
