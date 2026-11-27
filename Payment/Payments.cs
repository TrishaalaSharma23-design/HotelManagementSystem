using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Payment
{
    public class PaymentsDbContext : DbContext
    {
        public PaymentsDbContext(DbContextOptions<PaymentsDbContext> picups)
            : base(picups)
        {
        }

        public DbSet<Payments> Payment { get; set; }
    }
}