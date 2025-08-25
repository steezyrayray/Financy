using System.Data.Entity;

namespace Financy.Models
{
    public class FinancyContext : DbContext
    {
        public FinancyContext() : base()
        {

        }

        public DbSet<Transaction> Thingies { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
