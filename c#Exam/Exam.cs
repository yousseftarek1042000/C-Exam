using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam
{
    public abstract class Exam
    {
        public string ExamName { get; set; }
        public TimeSpan TimeOfExam { get; set; }
        public int NumberOfQuestions { get; set; }
        public List<Question> Questions { get; set; } = new List<Question>();

        protected Exam() { }

        protected Exam(string name, TimeSpan time)
        {
            ExamName = name;
            TimeOfExam = time;
        }

        public virtual void AddQuestion(Question q)
        {
            Questions.Add((Question)q.Clone());
            NumberOfQuestions = Questions.Count;
        }

        
        public abstract void ShowExam();

        public override string ToString()
        {
            return $"Exam: {ExamName} | Time: {TimeOfExam} | Questions: {NumberOfQuestions}";
        }
    }
}
