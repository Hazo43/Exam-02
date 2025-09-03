using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02
{
    public abstract class Question : IComparable<Question> //, ICloneable
    {

        public  string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public List<Answer> Answers { get; set; } 
        public int RightAnswerId { get; set; }

       

        public Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
            Answers = new List<Answer>();
        }


        public abstract void ShowQuestion();

        public bool CheckAnswer( int userAnswer)
        {
            return userAnswer == RightAnswerId;
        }

        public int CompareTo(Question other)
        {
            return this.Mark.CompareTo(other.Mark);
        }

    }
}
