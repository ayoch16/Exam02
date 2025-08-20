using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal abstract class Exam
    {
        public int Time { get; set; }  // in minutes
        public List<Question> Questions { get; set; }

        protected Exam(int time)
        {
            Time = time;
            Questions = new List<Question>();
        }

        public abstract void ShowExam();
    }

   
}
