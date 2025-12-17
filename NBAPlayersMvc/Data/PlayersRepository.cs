using NBAPlayersMvc.Models;

namespace NBAPlayersMvc.Data
{
    public static class PlayersRepository
    {
        private static readonly List<Player> players = new()
{
    new Player { Id = 1, Name = "LeBron James", Team = "Los Angeles Lakers", Position = "SF", Age = 40 },
    new Player { Id = 2, Name = "Stephen Curry", Team = "Golden State Warriors", Position = "PG", Age = 37 },
    new Player { Id = 3, Name = "Jayson Tatum", Team = "Boston Celtics", Position = "SF", Age = 27 },
    new Player { Id = 4, Name = "Kevin Durant", Team = "Phoenix Suns", Position = "SF", Age = 36 },
    new Player { Id = 5, Name = "Giannis Antetokounmpo", Team = "Milwaukee Bucks", Position = "PF", Age = 30 },
    new Player { Id = 6, Name = "Nikola Jokic", Team = "Denver Nuggets", Position = "C", Age = 30 },
    new Player { Id = 7, Name = "Luka Doncic", Team = "Dallas Mavericks", Position = "PG", Age = 26 },
    new Player { Id = 8, Name = "Joel Embiid", Team = "Philadelphia 76ers", Position = "C", Age = 31 },
    new Player { Id = 9, Name = "Jimmy Butler", Team = "Miami Heat", Position = "SF", Age = 35 },
    new Player { Id = 10, Name = "Anthony Davis", Team = "Los Angeles Lakers", Position = "PF", Age = 32 },
    new Player { Id = 11, Name = "Kyrie Irving", Team = "Dallas Mavericks", Position = "PG", Age = 33 },
    new Player { Id = 12, Name = "Jaylen Brown", Team = "Boston Celtics", Position = "SG", Age = 28 }
};


        public static List<Player> GetAll()
        {
            return players;
        }

        public static Player? GetById(int id)
        {
            return players.FirstOrDefault(p => p.Id == id);
        }

        public static void Add(Player player)
        {
            int newId = players.Count == 0 ? 1 : players.Max(p => p.Id) + 1;
            player.Id = newId;
            players.Add(player);
        }

        public static void Update(Player updatedPlayer)
        {
            var existing = GetById(updatedPlayer.Id);
            if (existing == null) return;

            existing.Name = updatedPlayer.Name;
            existing.Team = updatedPlayer.Team;
            existing.Position = updatedPlayer.Position;
            existing.Age = updatedPlayer.Age;
        }

        public static void Delete(int id)
        {
            var player = GetById(id);
            if (player != null)
            {
                players.Remove(player);
            }
        }
    }
}

