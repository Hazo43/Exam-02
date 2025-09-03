using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02.Dieferent_Question
{
    public class MSQQuestion : Question
    {
        public MSQQuestion( string body, int mark ): base( " MSQ Question" , body, mark) { }
        

        public override void ShowQuestion()
        {
            Console.WriteLine($" {Header}  Mark {Mark} \n ");
            Console.WriteLine($" {Body} + \n ");
            foreach (var items in Answers)
            {
                Console.WriteLine(items);
            }
            Console.WriteLine(" Please Enter The Answer Id ");
        }
    }
}
