using Exam_02.Dieferent_Question;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02.Two_Exam
{
    public class ParcticalExam : Exam
    {

     

        public ParcticalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions) { }

        public override void ShowExam()
        {
            
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                Console.WriteLine();
 
            }
        }
    
    }
}
