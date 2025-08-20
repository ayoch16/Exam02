using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class Practical:Exam
    {
        public Practical(int time) : base(time) { }

        public override void ShowExam()
        {
            Console.WriteLine($"--- Practical Exam (Time: {Time} min) ---");
            foreach (var q in Questions)
            {
                q.Display();
                Console.Write("Your answer: ");
                int userAnswer = int.Parse(Console.ReadLine());
                Console.WriteLine($"Correct Answer: {q.RightAnswerId}\n");
            }
        }

    }
}
