using Exam_02.Two_Exam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02
{
    public class Subject
    {

        public string SubjectName { get; set; }
        public int SubjectID { get; set; }
        public Exam ExamOfSubject { get; set; }


        public Subject( int subjectID , string subjectName)
        {
            SubjectName = subjectName;
            SubjectID = subjectID;
        }

        public override string ToString()
        {
            return $"Subject: {SubjectName} , Id: {SubjectID}";
        }

    }
}
