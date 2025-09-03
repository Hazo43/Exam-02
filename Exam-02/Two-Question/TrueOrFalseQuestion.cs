using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02.Dieferent_Question
{
    internal class TrueOrFalseQuestion : Question
    {
        public TrueOrFalseQuestion(string body, int mark) : base("True | False Question", body, mark) { }

        public override void ShowQuestion()
        {
            Console.WriteLine($" {Header}  Mark {Mark} \n ");
            Console.WriteLine($" {Body} + \n ");
            Console.WriteLine("1=True");
            Console.WriteLine("2=False");
            Console.WriteLine("Please Enter The answer Id (1 For True | 2 For False)");
        }
    }
}
