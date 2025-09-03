using Exam_02.Dieferent_Question;
using Exam_02.Two_Exam;
using System.Diagnostics;
using System.Collections.Generic;
using System.ComponentModel.Design;
namespace Exam_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stopwatch sw = new Stopwatch();

            // ===== Step 1: Choose Exam Type =====

            Console.WriteLine("Please Enter the type of Exam (1 for Practical | 2 for Final)");
            int examType = int.Parse(Console.ReadLine());

            Console.WriteLine("Please Enter the Time For Exam From (30 min to 180 min)");
            int time = int.Parse(Console.ReadLine());

            Console.WriteLine("Please Enter the Number of questions");
            int numQ = int.Parse(Console.ReadLine());


            Exam exam = new Exam();

            if (examType == 1)
                exam = new ParcticalExam(time, numQ);
            else if (examType == 2)
                exam = new FinalExam(time, numQ);
            else
                Console.WriteLine(" ----------- Error --------------");

                // ===== Step 2: Add Questions =====

                for (int i = 0; i < numQ; i++)
                {
                    Console.WriteLine("Please Enter the Type of Question (1 for MCQ | 2 For True | False)");
                    int qType = int.Parse(Console.ReadLine());

                    if (qType == 1) // MCQ
                    {
                        Console.WriteLine("MCQ Question");
                        Console.WriteLine("Please Enter Question Body");
                        string body = Console.ReadLine();
                        Console.WriteLine("Please Enter Question Mark");
                        int mark = int.Parse(Console.ReadLine());

                        MSQQuestion mcq = new MSQQuestion(body, mark);
                        Console.WriteLine("Choices Of Question");
                        for (int c = 1; c <= 3; c++)
                        {
                            Console.WriteLine($"Please Enter Choice number {c}");
                            string choice = Console.ReadLine();
                            mcq.Answers.Add(new Answer(c, choice));   // answerId -> c , Answertext -> choice 
                        }
                        Console.WriteLine("Please Enter the right answer id");
                        mcq.RightAnswerId = int.Parse(Console.ReadLine());

                        exam.Questions.Add(mcq);             // checkAnswer 
                    }
                    else if (qType == 2) // True/False
                    {
                        Console.WriteLine("True | False Question");
                        Console.WriteLine("Please Enter Question Body");
                        string body = Console.ReadLine();
                        Console.WriteLine("Please Enter Question Mark");
                        int mark = int.Parse(Console.ReadLine());

                        TrueOrFalseQuestion tf = new TrueOrFalseQuestion(body, mark);

                        tf.Answers.Add(new Answer(1, "True"));
                        tf.Answers.Add(new Answer(2, "False"));

                        Console.WriteLine("Please Enter the right answer id (1 for true | 2 for false)");
                        tf.RightAnswerId = int.Parse(Console.ReadLine());

                        exam.Questions.Add(tf);
                    }

                    else
                        Console.WriteLine("--------------- Error --------------");
                }

            // ===== Step 3: Start Exam =====

            Console.WriteLine("Do you want to Start Exam (Y|N)");
            string start = Console.ReadLine();
            if (  start == "y" || start == "Y")
            {
                sw.Start();
                int grade = 0;
                foreach (var q in exam.Questions)
                {
                    q.ShowQuestion();
                    int ansId = int.Parse(Console.ReadLine());
                    if (ansId == q.RightAnswerId)
                    {
                        grade += q.Mark;
                    }
                }
                
                    sw.Stop();

                // ===== Results =====
                Console.WriteLine();
                int counter = 1;
                foreach (var q in exam.Questions)
                {
                    Console.WriteLine($"Question {counter} : {q.Body}");
                    Console.WriteLine($"Your Answer => {q.Answers[q.RightAnswerId - 1].AnswerText}");
                    Console.WriteLine($"Your Answer => {q.Answers[q.RightAnswerId - 1].AnswerText}");
                    counter++;
                }

                Console.WriteLine($"Your Grade is {grade} from {grade}");
                Console.WriteLine($"Time = {sw.Elapsed}");
            }

            else
                Console.WriteLine(" Ok ");

          
        }
    }
}
