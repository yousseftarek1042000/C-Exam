using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion() : base() { }
        public TrueFalseQuestion(int id, string header, string body, double mark) : base(id, header, body, mark)
        {
            
            Answers.Add(new Answer(1, "True", false));
            Answers.Add(new Answer(2, "False", false));
        }

        public void SetCorrect(bool isTrue)
        {
            var trueAns = Answers.FirstOrDefault(a => a.AnswerText.Equals("True", StringComparison.OrdinalIgnoreCase));
            var falseAns = Answers.FirstOrDefault(a => a.AnswerText.Equals("False", StringComparison.OrdinalIgnoreCase));
            if (trueAns != null) trueAns.IsCorrect = isTrue;
            if (falseAns != null) falseAns.IsCorrect = !isTrue;
        }

        public override void ShowQuestion()
        {
            Console.WriteLine(this.ToString());
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }

        
        public override double Evaluate(object userResponse)
        {
            if (!(userResponse is int sel)) return 0.0;
            var selected = Answers.FirstOrDefault(a => a.AnswerId == sel);
            if (selected == null) return 0.0;
            return selected.IsCorrect ? Mark : 0.0;
        }
    }
}
