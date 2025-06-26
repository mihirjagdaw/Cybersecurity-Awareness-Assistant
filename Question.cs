using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityAwarenessChatbot
{
    class Question
    {
        public string question { get; set; }

        public List<string> answers { get; set; }

        public int correctAnswerIndex { get; set; }

        public string explanation { get; set; }
    }
}
