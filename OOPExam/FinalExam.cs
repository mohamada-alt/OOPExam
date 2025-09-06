using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, int numQuestions) : base(time, numQuestions) { }

        public override void ShowExam()
        {
            Console.WriteLine("===== Final Exam =====");
            foreach (var q in Questions)
            {
                q.Show();
            }
            Console.WriteLine("Grade will be calculated after submission.");
        }
    }

}
