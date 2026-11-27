using CarRentalSystem.Models;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.SqlServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;


namespace KooliProjekt.Application.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Client> Client { get; set; }
        public DbSet<Car> Car { get; set; }
        public DbSet<Renting> Renting { get; set; }
        public DbSet<Invoice> Invoice { get; set; }
        
protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Client>().HasData(SeedData.Clients);
            modelBuilder.Entity<Car>().HasData(SeedData.Cars);
            modelBuilder.Entity<Renting>().HasData(SeedData.Rentings);

            // Exclude the navigation property "Renting" so EF Core HasData only gets scalar values
            var invoiceSeedData = SeedData.Invoices.Select(i => new Invoice
            {
                Id = i.Id,
                CarBrand = i.CarBrand,
                CarType = i.CarType,
                CarLicencePlate = i.CarLicencePlate,
                ClientName = i.ClientName,
                RentingId = i.RentingId
            });

            modelBuilder.Entity<Invoice>().HasData(invoiceSeedData);
        }
    }
}