using Microsoft.EntityFrameworkCore;
using Szekely_Izolda_Lab2.Models;

namespace Szekely_Izolda_Lab2.Data
{
    public class Szekely_Izolda_Lab2Context : DbContext
    {
        public Szekely_Izolda_Lab2Context(DbContextOptions<Szekely_Izolda_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Book> Book { get; set; } = default!;
    }
}

