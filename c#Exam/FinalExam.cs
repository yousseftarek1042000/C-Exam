using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam
{
    public class FinalExam : Exam
    {
        public FinalExam(string name, TimeSpan time) : base(name, time) { }

        public override void ShowExam()
        {
            Console.WriteLine($" Final Exam: {ExamName} ");
            Console.WriteLine($"Duration: {TimeOfExam}");
            Console.WriteLine();

            double totalMarks = 0.0;
            double earnedMarks = 0.0;

            foreach (var q in Questions)
            {
                q.ShowQuestion();

                
                if (q is MCQQuestion)
                {
                    Console.Write("Enter comma separated answer IDs (e.g. 1 or 1,3): ");
                    var input = Console.ReadLine();
                    var picks = new List<int>();
                    if (!string.IsNullOrWhiteSpace(input))
                    {
                        picks = input.Split(',')
                                     .Select(s => int.TryParse(s.Trim(), out var n) ? n : -1)
                                     .Where(n => n > 0).ToList();
                    }
                    double score = q.Evaluate(picks);
                    Console.WriteLine($"Score for this question: {score}/{q.Mark}\n");
                    earnedMarks += score;
                    totalMarks += q.Mark;
                }
                else if (q is TrueFalseQuestion)
                {
                    Console.Write("Enter 1 for True, 2 for False: ");
                    var input = Console.ReadLine();
                    int sel = int.TryParse(input, out var n) ? n : -1;
                    double score = q.Evaluate(sel);
                    Console.WriteLine($"Score for this question: {score}/{q.Mark}\n");
                    earnedMarks += score;
                    totalMarks += q.Mark;
                }
                else
                {
                    
                    totalMarks += q.Mark;
                }
            }

            Console.WriteLine($"Final result: {earnedMarks}/{totalMarks} ({(totalMarks == 0 ? 0 : (earnedMarks / totalMarks * 100)):0.##}%)");
            Console.WriteLine(" End of Final Exam \n");
        }
    }
}
