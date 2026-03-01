using Microsoft.EntityFrameworkCore;
using Stadium.Entities;

namespace Stadium.DataLayer
{
    public class StadiumContext : DbContext
    {
        public DbSet<CrowdData> CrowdData { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=stadium.db");
        }

        public async Task RecreateCrowdDataTableAsync()
        {
            // Drop table if exists
            await Database.ExecuteSqlRawAsync("DROP TABLE IF EXISTS CrowdData;");

            // Recreate table
            await Database.ExecuteSqlRawAsync(@"
            CREATE TABLE CrowdData (
                CrowdDataId INTEGER PRIMARY KEY AUTOINCREMENT,
                Gate TEXT NOT NULL,
                TimeStamp DATETIME NOT NULL,
                NumberOfPeople INTEGER NOT NULL,
                Type TEXT NOT NULL
            );
        ");
        }

        public async Task SeedCrowdDataAsync()
        {
            if (!await CrowdData.AnyAsync(cd => cd.Gate == "A" && cd.Type == "Entry"))
            {
                CrowdData.Add(new CrowdData
                {
                    Gate = "Gate A",
                    TimeStamp = new DateTime(2026, 3, 1, 15, 0, 0),
                    NumberOfPeople = 10,
                    Type = "enter"
                });
            }

            if (!await CrowdData.AnyAsync(cd => cd.Gate == "A" && cd.Type == "Entry"))
            {
                CrowdData.Add(new CrowdData
                {
                    Gate = "Gate A",
                    TimeStamp = new DateTime(2026, 3, 1, 15, 5, 0),
                    NumberOfPeople = 15,
                    Type = "enter"
                });
            }

            if (!await CrowdData.AnyAsync(cd => cd.Gate == "A" && cd.Type == "Entry"))
            {
                CrowdData.Add(new CrowdData
                {
                    Gate = "Gate A",
                    TimeStamp = new DateTime(2026, 3, 1, 17, 0, 0),
                    NumberOfPeople = 25,
                    Type = "exit"
                });
            }

            if (!await CrowdData.AnyAsync(cd => cd.Gate == "B" && cd.Type == "Exit"))
            {
                CrowdData.Add(new CrowdData
                {
                    Gate = "Gate B",
                    TimeStamp = new DateTime(2026, 3, 1, 15, 5, 0),
                    NumberOfPeople = 30,
                    Type = "enter"
                });
            }

            if (!await CrowdData.AnyAsync(cd => cd.Gate == "B" && cd.Type == "Exit"))
            {
                CrowdData.Add(new CrowdData
                {
                    Gate = "Gate B",
                    TimeStamp = new DateTime(2026, 3, 1, 15, 30, 0),
                    NumberOfPeople = 3,
                    Type = "exit"
                });
            }

            if (!await CrowdData.AnyAsync(cd => cd.Gate == "B" && cd.Type == "Exit"))
            {
                CrowdData.Add(new CrowdData
                {
                    Gate = "Gate B",
                    TimeStamp = new DateTime(2026, 3, 1, 15, 35, 0),
                    NumberOfPeople = 27,
                    Type = "exit"
                });
            }

            await SaveChangesAsync();
        }
    }
}
