using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class McqQuestion:Question
    {
        public McqQuestion(string body, int mark, List<Answer> options)
        : base("MCQ", body, mark)
        {
            AnswerList.AddRange(options);
        }

        public override void Display()
        {
            Console.WriteLine(this);
            foreach (var ans in AnswerList)
                Console.WriteLine(ans);
        }
    }
}
