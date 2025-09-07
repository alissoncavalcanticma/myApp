using Microsoft.EntityFrameworkCore;
using myAPP.Models;

namespace myAPP.Data {

    public class AppDBContext : DbContext{ 
    
        public AppDBContext(DbContextOptions options) : base(options) { }

        public DbSet<Personagem> personagem { get; set; }
    }
}