using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Exam_02.Two_Exam
{



    public abstract class Exam
    {
        public int TimeOfExam { get; set; }
        public int NumberOFQuestion 
        {  
            get
            {
                return Questions.Count;
            } 
        }
        public List<Question> Questions { get; set; } = new List<Question>();

        public abstract void ShowExam();

    }
}
