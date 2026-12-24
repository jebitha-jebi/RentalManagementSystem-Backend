using Microsoft.EntityFrameworkCore;
using RentEase.Domain.Entities;

namespace RentEase.WebApi.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Rental> Rentals { get; set; }
    }
}
