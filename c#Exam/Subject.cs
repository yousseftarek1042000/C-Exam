using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam TheExam { get; set; }

        public Subject() { }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }

        public void CreateFinalExam(string examName, TimeSpan duration)
        {
            TheExam = new FinalExam(examName, duration);
        }

        public void CreatePracticalExam(string examName, TimeSpan duration)
        {
            TheExam = new PracticalExam(examName, duration);
        }

        public override string ToString()
        {
            return $"{SubjectId}: {SubjectName} (Exam: {(TheExam != null ? TheExam.ExamName : "None")})";
        }
    }
}
