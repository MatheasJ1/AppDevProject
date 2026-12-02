using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaGame.Models;
using System.IO;

namespace TriviaGame.Data
{
    internal class CSVFileManager
    {
        public List<Player> LoadPlayers()
        {
            List<Player> players = new List<Player>();
            if (!System.IO.File.Exists("players.csv"))
            {
                return players;
            }
            String[] lines = System.IO.File.ReadAllLines("players.csv");
            foreach (String line in lines)
            {
                String[] parts = line.Split(',');
                if (parts.Length != 2)
                {
                    continue; // Skip invalid lines
                }
                String name = parts[0];
                try
                {
                    int highScore = Int32.Parse(parts[1]);
                    Player player = new Player(name, highScore);
                    players.Add(player);

                }
                catch (FormatException)
                {

                    Console.WriteLine($"Invalid high score for player {name}: {parts[1]}");
                    continue; 
                }
                
            }
            return players;
        }
        public void SavePlayers(List<Player> players)
        {
            List<String> lines = new List<String>();
            foreach (Player player in players)
            {
                String line = player.Name + "," + player.HighScore;
                lines.Add(line);
            }
            System.IO.File.WriteAllLines("players.csv", lines);
        }
        public List<Question> LoadQuestions()
        {
            List<Question> questions = new List<Question>();

            if (!System.IO.File.Exists("questions.csv"))
            {
                return questions;
            }

            String[] lines = System.IO.File.ReadAllLines("questions.csv");

            foreach (String line in lines)
            {
                String[] parts = line.Split(',');

                if (parts.Length != 2)
                {
                    continue;
                }

                String questionText = parts[0];
                String correctAnswer = parts[1];

                Question question = new Question(questionText, correctAnswer);
                questions.Add(question);
            }

            return questions;
        }
    }
}
