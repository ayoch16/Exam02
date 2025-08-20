namespace Exam02
{
    internal class Program
    {
        static void Main()
        {
            Subject math = new Subject(1, "Mathematics");

          
            Exam exam = new FinalExam(60);  
            math.CreateExam(exam);

            // Add questions
            var q1 = new TrueFalseQuestion("2 + 2 = 4?", 5);
            q1.RightAnswerId = 1;

            var q2 = new McqQuestion("What is 5 * 3?", 10,
                new List<Answer>
                {
                new Answer(1, "10"),
                new Answer(2, "15"),
                new Answer(3, "20")
                });
            q2.RightAnswerId = 2;

            exam.Questions.Add(q1);
            exam.Questions.Add(q2);


            Console.WriteLine($"Exam for Subject: {math}");
            exam.ShowExam();
        }
    }
}
