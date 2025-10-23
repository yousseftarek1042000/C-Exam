using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam
{
    public class MCQQuestion : Question
    {
        public MCQQuestion() : base() { }
        public MCQQuestion(int id, string header, string body, double mark) : base(id, header, body, mark) { }

        public override void ShowQuestion()
        {
            Console.WriteLine(this.ToString());
            foreach (var ans in Answers)
            {
                Console.WriteLine(ans.ToString());
            }
        }

        
        public override double Evaluate(object userResponse)
        {
            if (!(userResponse is List<int> selections) || selections.Count == 0)
                return 0.0;


            var correctIds = Answers.Where(a => a.IsCorrect).Select(a => a.AnswerId).OrderBy(x => x).ToList();
            var selectedIds = selections.OrderBy(x => x).ToList();

            if (correctIds.SequenceEqual(selectedIds))
                return Mark;

            
            int correctPicked = selectedIds.Intersect(correctIds).Count();
            if (correctIds.Count > 0)
            {
                return (Mark * ((double)correctPicked / correctIds.Count));
            }

            return 0.0;
        }
    }
}
