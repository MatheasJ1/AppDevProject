using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TriviaGame.Models
{
    internal class Question
    {
        String questionText;
        String correctAnswer;

        public String QuestionText
        {
            get { return questionText; }
        }
        public String CorrectAnswer
        {
            get { return correctAnswer; }
        }
        public Question(String questionText, String correctAnswer)
        {
            this.questionText = questionText;
            this.correctAnswer = correctAnswer;
        }
        public bool CheckAnswer(string answer)
        {
            if (string.IsNullOrWhiteSpace(answer))
            {
                return false;
            }

            answer = answer.Trim();

            return answer.IndexOf(correctAnswer, StringComparison.OrdinalIgnoreCase) >= 0
                || correctAnswer.IndexOf(answer, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
