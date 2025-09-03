using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Exam_02.Two_Exam
{



    public  class Exam
    {
        public int TimeOfExam { get; set; }
        public int NumberOFQuestion {  get; set; }
        public List<Question> Questions { get; set; }

        public Exam()
        {
            
        }

        public Exam( int time , int numberofquestion) 
        {
           TimeOfExam = time;
            NumberOFQuestion = numberofquestion;
            Questions = new List<Question>();
        }

        public virtual void ShowExam()
        {
            Console.WriteLine();
        }

        

    }
}
