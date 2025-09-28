using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizNamespace
{
    class Question
    {
        public string? QuestionText { get; set; }
        public List<string> Variants { get; set; } = [];
        public int CorrectAnswerIndex { get; set; }
        public override string ToString()
        {
            string question = $"{QuestionText}\n";
            foreach (var variant in Variants)
            {
                question += Variants.IndexOf(variant) + 1 + ". " + variant +"\n";
            }
            return question;
        }
    }
}
