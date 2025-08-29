using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02
{
    public  class Question
    {

        public  string Header { get; set; }
        public string Body { get; set; }
         public double Mark { get; set; }
        public Answers [] ListAnswers {  get; set; }

        public Question()
        {
            
        }

        public Question(string header, string body, double mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        public override string ToString()
                        => $" Header : {Header }  , Body : {Body} , Mark : {Mark} ";
        


    }
}
