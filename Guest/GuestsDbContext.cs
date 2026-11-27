using Microsoft.EntityFrameworkCore;
using HotelManagement.Guest; // or the namespace where Guests.cs resides

namespace HotelManagement
{
    public class GuestsDbContext : DbContext
    {
        public GuestsDbContext(DbContextOptions<GuestsDbContext> options) : base(options)
        {
        }

        public DbSet<Guests> Guests { get; set; }
    }
}