using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class FinalExam:Exam
    {
        public FinalExam(int time) : base(time) { }

        public override void ShowExam()
        {
            Console.WriteLine($"--- Final Exam (Time: {Time} min) ---");
            int score = 0;
            foreach (var q in Questions)
            {
                q.Display();
                Console.Write("Your answer: ");
                int userAnswer = int.Parse(Console.ReadLine());

                if (userAnswer == q.RightAnswerId)
                    score += q.Mark;
            }
            Console.WriteLine($"\nYour Total Score: {score}");
        }
    }
}
