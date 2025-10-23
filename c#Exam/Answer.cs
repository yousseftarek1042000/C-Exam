using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam
{
    public class Answer : ICloneable
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
        public bool IsCorrect { get; set; }

        public Answer() { }

        public Answer(int id, string text, bool isCorrect = false)
        {
            AnswerId = id;
            AnswerText = text;
            IsCorrect = isCorrect;
        }

        public object Clone()
        {
            return new Answer(AnswerId, AnswerText, IsCorrect);
        }

        public override string ToString()
        {
            return $"{AnswerId}. {AnswerText}";
        }
    }
}
