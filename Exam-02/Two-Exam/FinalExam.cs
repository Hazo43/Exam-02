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
        public FinalExam(int time, int numberofquestion) : base(time, numberofquestion) { }
        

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
