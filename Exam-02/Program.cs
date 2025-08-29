namespace Exam_02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Subject sublect = new Subject();
            sublect.SubjectID = 10;
            sublect.SubjectName = "Test";
            sublect.ExamOfSubject.ShowExam();
            


        }
    }
}
