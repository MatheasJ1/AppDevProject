using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaGame.Models;
using TriviaGame.Data;

namespace TriviaGame.Managers
{
    internal class GameManager
    {
        private List<Question> questions;
        private List<Question> remainingQuestions;
        private Random random;
        private Question currentQuestion;
        private int score;
        private bool isGameOver;
        public int Score
        {
            get { return score; }
        }

        public Question CurrentQuestion
        {
            get { return currentQuestion; }
        }

        public bool IsGameOver
        {
            get { return isGameOver; }
        }
        public GameManager()
        {
            CSVFileManager fileManager = new CSVFileManager();
            random = new Random();
            questions = fileManager.LoadQuestions();
            remainingQuestions = new List<Question>();
            score = 0;
            isGameOver = true;
        }
        public void StartGame()
        {
            remainingQuestions = new List<Question>(questions);
            score = 0;
            isGameOver = false;
            currentQuestion = null;
            NextQuestion();
        }
        public Question NextQuestion()
        {
            if (remainingQuestions.Count == 0)
            {
                isGameOver = true;
                currentQuestion = null;
                return null;
            }
            int index = random.Next(remainingQuestions.Count);
            currentQuestion = remainingQuestions[index];
            remainingQuestions.RemoveAt(index);
            return currentQuestion;
        }
        public bool SubmitAnswer(string answer)
        {
            if (currentQuestion == null || isGameOver)
            {
                return false;
            }
            bool isCorrect = currentQuestion.CheckAnswer(answer);
            if (isCorrect)
            {
                score++;
                NextQuestion();
            } else
            {
                isGameOver = true;
            }
            return isCorrect;
        }
    }
}
