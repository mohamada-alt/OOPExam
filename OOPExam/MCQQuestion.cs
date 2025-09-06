using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public class MCQQuestion : Question
    {
        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }

        public MCQQuestion(string header, string body, int mark, Answer[] answers, Answer right)
            : base(header, body, mark)
        {
            AnswerList = answers;
            RightAnswer = right;
        }

        public override void ShowQuestion()
        {
            Console.WriteLine($"{Header}: {Body} ({Mark} Marks)");
            foreach (var ans in AnswerList)
            {
                Console.WriteLine(ans);
            }
        }

        public override void Show()
        {
            throw new NotImplementedException();
        }
    }

}
