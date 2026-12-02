using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TriviaGame.Models
{
    internal class Player
    {
        String name;
        int highScore;
        public string Name
        {
            get { return name; }
        }

        public int HighScore
        {
            get { return highScore; }
        }

        public Player(String name, int highScore = 0)
        {
            this.name = name;
            this.highScore = highScore;

        }
        public void UpdateHighScore(int newScore)
        {
            if (newScore > highScore)
            {
                highScore = newScore;
            }
        }
      
        public override String ToString()
        {
            return name + " " + highScore;
        } 
    }
}
