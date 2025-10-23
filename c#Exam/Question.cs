using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam
{
    public abstract class Question : ICloneable,IComparable<Question>
    {
        public int QuestionId { get; set; }
        public string Header { get; set; }
        public string Body { get; set; }
        public double Mark { get; set; }

        
        public List<Answer> Answers { get; set; } = new List<Answer>();

        protected Question() { }

        protected Question(int id, string header, string body, double mark)
        {
            QuestionId = id;
            Header = header;
            Body = body;
            Mark = mark;
        }

        
        public abstract void ShowQuestion();

        
        public abstract double Evaluate(object userResponse);

        public virtual object Clone()
        {
            Question copy = (Question)this.MemberwiseClone();
            copy.Answers = this.Answers.Select(a => (Answer)a.Clone()).ToList();
            return copy;
        }

        public int CompareTo(Question other)
        {
            if (other == null) return 1;
            return this.Mark.CompareTo(other.Mark);
        }

        public override string ToString()
        {
            return $"{QuestionId}: {Header} (Mark: {Mark})\n{Body}";
        }
    }
}

