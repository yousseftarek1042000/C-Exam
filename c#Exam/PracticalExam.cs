using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam
{
    public class PracticalExam : Exam
    {
        public PracticalExam(string name, TimeSpan time) : base(name, time) { }

        public override void ShowExam()
        {
            Console.WriteLine($" Practical Exam: {ExamName}");
            Console.WriteLine($"Duration: {TimeOfExam}");
            Console.WriteLine();

            
            var studentResponses = new Dictionary<int, object>();

            foreach (var q in Questions)
            {
                q.ShowQuestion();
                if (q is MCQQuestion)
                {
                    Console.Write("Enter comma-separated answer IDs (e.g. 1 or 1,3): ");
                    var input = Console.ReadLine();
                    var picks = new List<int>();
                    if (!string.IsNullOrWhiteSpace(input))
                    {
                        picks = input.Split(',')
                                     .Select(s => int.TryParse(s.Trim(), out var n) ? n : -1)
                                     .Where(n => n > 0).ToList();
                    }
                    studentResponses[q.QuestionId] = picks;
                }
                else if (q is TrueFalseQuestion)
                {
                    Console.Write("Enter 1 for True, 2 for False: ");
                    var input = Console.ReadLine();
                    int sel = int.TryParse(input, out var n) ? n : -1;
                    studentResponses[q.QuestionId] = sel;
                }
                Console.WriteLine();
            }

            
            Console.WriteLine(" Practical Exam Results (Correct Answers) ");
            foreach (var q in Questions)
            {
                Console.WriteLine(q.ToString());
                if (q.Answers != null && q.Answers.Count > 0)
                {
                    Console.WriteLine("Correct Answer(s):");
                    foreach (var a in q.Answers.Where(x => x.IsCorrect))
                    {
                        Console.WriteLine(a.ToString());
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine(" End of Practical Exam \n");
        }

    }
}
