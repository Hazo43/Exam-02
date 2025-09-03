using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02
{
    public class Answer : ICloneable
    {
     

        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
     

        public Answer(int answerId, string answerText)
        {
            AnswerId = answerId;
            AnswerText = answerText;
            
        }

        public object Clone()
        {
            return new Answer(this.AnswerId, this.AnswerText);
        }

        public override string ToString()
                  => $"{AnswerId}. {AnswerText} ";

       

    }
}
