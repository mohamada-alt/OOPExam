using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public object RightAnswer { get; internal set; }

        public Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        public abstract void ShowQuestion();
        public abstract void Show();

        // ICloneable
        public object Clone()
        {
            return this.MemberwiseClone();
        }

        // IComparable (حسب العلامة)
        public int CompareTo(Question other)
        {
            return this.Mark.CompareTo(other.Mark);
        }

        public override string ToString()
        {
            return $"{Header}: {Body} ({Mark} Marks)";
        }
    }
}
