

///<summary>
/// I, Ali  Abubaker, student number 123456789, certify that this material is my original work. No other person's work has been used without due acknowledgment and I have not made my work available to anyone else.
/// 
/// this class contain contex for database
/// </summary>
/// 
using Microsoft.EntityFrameworkCore;

namespace assignment1.Models
{
    public class GameContext : DbContext
    {
        public GameContext(DbContextOptions<GameContext> options) : base(options) { }

        public DbSet<Game> Games { get; set; }
    }
}