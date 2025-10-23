namespace c_Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject math = new Subject(1, "Mathematics");
            math.CreateFinalExam("Math Final - Term 1", TimeSpan.FromMinutes(90));

            
            MCQQuestion q1 = new MCQQuestion(1, "Multiple Choice: Algebra", "Solve for x: 2x + 3 = 11", 5);
            q1.Answers.Add(new Answer(1, "x = 4", true));
            q1.Answers.Add(new Answer(2, "x = 5", false));
            q1.Answers.Add(new Answer(3, "x = 3", false));

            TrueFalseQuestion q2 = new TrueFalseQuestion(2, "True/False: Geometry", "A triangle's angles sum to 180 degrees.", 2);
            q2.SetCorrect(true);

            MCQQuestion q3 = new MCQQuestion(3, "MCQ: Calculus", "Which is derivative of x^2 ?", 3);
            q3.Answers.Add(new Answer(1, "2x", true));
            q3.Answers.Add(new Answer(2, "x", false));
            q3.Answers.Add(new Answer(3, "x^2", false));

            math.TheExam.AddQuestion(q1);
            math.TheExam.AddQuestion(q2);
            math.TheExam.AddQuestion(q3);

            
            Subject comp = new Subject(2, "Computer Science");
            comp.CreatePracticalExam("CS Practical", TimeSpan.FromMinutes(60));

            MCQQuestion p1 = new MCQQuestion(10, "Programming", "Which symbol denotes 'not' in C#?", 2);
            p1.Answers.Add(new Answer(1, "!", true));
            p1.Answers.Add(new Answer(2, "~", false));
            p1.Answers.Add(new Answer(3, "not", false));

            TrueFalseQuestion p2 = new TrueFalseQuestion(11, "Logic", "C# is case-sensitive.", 1);
            p2.SetCorrect(true);

            comp.TheExam.AddQuestion(p1);
            comp.TheExam.AddQuestion(p2);

            
            Console.WriteLine("Running Final Exam (Math)\n");
            math.TheExam.ShowExam();

            Console.WriteLine("Running Practical Exam (CS)\n");
            comp.TheExam.ShowExam();

            Console.WriteLine("End of Demo");
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
