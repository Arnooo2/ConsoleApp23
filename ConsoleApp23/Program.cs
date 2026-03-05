using Microsoft.EntityFrameworkCore;
namespace ConsoleApp23
{
    public class FootballTeamContext : DbContext
    {
        public DbSet<FootballTeam> FootballTeams { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=FootballTeams.db");
        }
    }

    public class FootballTeam
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int PlayersCount { get; set; }
        public int FoundedYear { get; set; }
        public int LastWinYear { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            FootballTeamContext dbContext = new FootballTeamContext();
            dbContext.Database.EnsureCreated();

            FootballTeam team1 = new FootballTeam()
            {
                Name = "Barcelona",
                City = "Barcelona",
                PlayersCount = 25,
                FoundedYear = 1899,
                LastWinYear = 2023
            };

            FootballTeam team2 = new FootballTeam()
            {
                Name = "Real Madrid",
                City = "Madrid",
                PlayersCount = 25,
                FoundedYear = 1902,
                LastWinYear = 2024
            };

            FootballTeam team3 = new FootballTeam()
            {
                Name = "Manchester City",
                City = "Manchester",
                PlayersCount = 24,
                FoundedYear = 1880,
                LastWinYear = 2023
            };

            dbContext.FootballTeams.Add(team1);
            dbContext.FootballTeams.Add(team2);
            dbContext.FootballTeams.Add(team3);

            dbContext.SaveChanges();

            List<FootballTeam> teams = dbContext.FootballTeams.ToList();

            Console.ReadLine();
        }
    }
}