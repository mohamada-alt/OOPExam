using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public class TrueFalseQuestion : Question
    {
        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }

        public TrueFalseQuestion(string header, string body, int mark, Answer right)
            : base(header, body, mark)
        {
            AnswerList = new Answer[]
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };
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
