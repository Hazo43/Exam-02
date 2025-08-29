using Exam_02.Dieferent_Question;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02.Two_Exam
{
    public class FinalExam : Exam
    {

        public void AddQuestion(Question question)
        {
            if (question is MSQQuestion| question is TrueOrFalseQuestion )
            {
                Questions.Add(question);
            
            }
            else
            {
                throw new Exception(" Only ( True or False ) And  ( MSQ ) Questions ");
            }
        }

        public override void ShowExam()
        {
            
        }
    }
}
