using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkCore.Data
{

    public class FootBallLeagueDbContext : DbContext
    {
        private string DbPath;

        public FootBallLeagueDbContext()
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            DbPath = Path.Combine(path, "FootballLeague_Efcore.db");
        }
        public DbSet<Team> Teams { get; set; } // DbSet d'objets Team et la table est nommée Teams.
        public DbSet<Coach> Coaches { get; set; } // DbSetd'objets Coach, la table est nommées Coachs.

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=FootballLeague_EfCore; Encrypt=False");
        }

    }
}
