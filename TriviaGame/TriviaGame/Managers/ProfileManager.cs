using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaGame.Data;
using TriviaGame.Models;

namespace TriviaGame.Managers
{
    internal class ProfileManager
    {
        private List<Player> players;
        private CSVFileManager fileManager;

        public ProfileManager()
        {
            fileManager = new CSVFileManager();
            players = fileManager.LoadPlayers();
        }
        public List<Player> GetPlayers()
        {
            return players;
        }
        public Player FindPlayer(string name)
        {
            return players.FirstOrDefault(p =>
                string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        }
        public bool CreatePlayer(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            name = name.Trim();

            if (name.Contains(",") || name.Contains("\n") || name.Contains("\r"))
            {
                return false;
            }
            if (FindPlayer(name) != null)
            {
                return false; // Player already exists
            }
            Player newPlayer = new Player(name);
            players.Add(newPlayer);
            SaveProfiles();
            return true;
        }
        public void SaveProfiles()
        {
            fileManager.SavePlayers(players);
        }
        public List<Player> GetScoreboard()
        {
            return players.OrderByDescending(p => p.HighScore).ToList();
        }
    }
}
