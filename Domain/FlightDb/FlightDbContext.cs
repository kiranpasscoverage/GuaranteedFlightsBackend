using Domain.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Domain.FlightDb
{
    public class FlightDbContext : IdentityDbContext<User, Role, Guid>
    {
        public FlightDbContext()
        {
        }
        public FlightDbContext(DbContextOptions<FlightDbContext> options) : base(options) { }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<FlightOffer> FlightOffers { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Fee> Fees { get; set; }
        public DbSet<Price> Prices { get; set; }
        public DbSet<Segment> Segments { get; set; }
        public DbSet<Tax> Taxes { get; set; }
        public DbSet<FlightOrder> FlightOrders { get; set; }
        public DbSet<AirLinesMaster> AirLinesMasters { get; set; }
        public DbSet<CityMaster> CityMasters { get; set; }
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
        public DbSet<Traveler> Travelers { get; set; }
        public DbSet<TravelerFlightOrderMapper> TravelerFlightOrderMappers { get; set; }
        public DbSet<ConfigTax> ConfigTaxes { get; set; }

        public DbSet<AppConfiguration> AppConfigurations { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            try
            {

                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<Fee>()
                    .Property(f => f.Amount)
                    .HasPrecision(18, 4);

                modelBuilder.Entity<Price>()
                    .Property(p => p.Total)
                    .HasPrecision(18, 4);
                modelBuilder.Entity<Price>()
                    .Property(p => p.Base)
                    .HasPrecision(18, 4);
                modelBuilder.Entity<Price>()
                    .Property(p => p.GrandTotal)
                    .HasPrecision(18, 4);
                modelBuilder.Entity<Price>()
                    .Property(p => p.RefundableTaxes)
                    .HasPrecision(18, 4);

                modelBuilder.Entity<Tax>()
                    .Property(t => t.Amount)
                    .HasPrecision(18, 4);

                modelBuilder.Entity<PaymentTransaction>()
                    .Property(p => p.Amount)
                    .HasPrecision(18, 4);
                modelBuilder.Entity<PaymentTransaction>()
                    .Property(p => p.AmountReceived)
                    .HasPrecision(18, 4);

                modelBuilder.Entity<ConfigTax>()
                    .Property(c => c.ConfigValue)
                    .HasPrecision(18, 4);
            }
            catch (Exception ex)
            {
                Console.WriteLine("🔥 OnModelCreating exception:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }




    }
}

