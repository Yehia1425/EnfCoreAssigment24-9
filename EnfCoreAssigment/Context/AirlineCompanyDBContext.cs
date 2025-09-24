using AssigmentENF.Models;
using EnfCoreAssigment.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnfAssigment02.Context
{
    internal class AirlineCompanyDBContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=AirLineContext;Trusted_Connection=true;TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AirlineCompanyDBContext).Assembly);

            #region AirLine and AirCarft One To Many 

            modelBuilder.Entity<AirCraft>()
                .HasOne(a => a.AirLineManger)
                .WithMany(AC => AC.AirCrafts)
                .HasForeignKey(a => a.AirlineId)
                .IsRequired();
            #endregion

            #region AirLine and Employee One to Many
            modelBuilder.Entity<Employee>()
           .HasOne(E => E.AirLineWork)
           .WithMany(Al => Al.Employees)
           .HasForeignKey(E => E.Al_Id)
           .IsRequired();
            #endregion

            #region AirLine and Transaction One To Many
            modelBuilder.Entity<Transaction01>()
             .HasOne(Tran => Tran.AirlineRecord)
             .WithMany(Al => Al.Transactionss)
             .HasForeignKey(Tran => Tran.Al_Id)
             .IsRequired();
            #endregion

            #region AirCarft and Crew One to One
            modelBuilder.Entity<AirCraft>()
           .HasOne(A => A.Crews)
           .WithOne(C => C.AirCrafts)
           .HasForeignKey<Crew>(C => C.AirCraftId)
           .IsRequired();
            #endregion

            #region AirCarft and Route Many to Many


            modelBuilder.Entity<AircraftRoute>()
                .HasOne(ar => ar.AircraftSSS)
                .WithMany(a => a.AircraftRoutes)
                .HasForeignKey(ar => ar.AircraftId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AircraftRoute>()
                .HasOne(ar => ar.RouteS)
                .WithMany(r => r.AircraftRoutes)
                .HasForeignKey(ar => ar.RouteId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AircraftRoute>()
                .HasKey(ar => new { ar.AircraftId, ar.RouteId });



            #endregion



        }

        public DbSet<AirCraft> AirCrafts { get; set; }
        public DbSet<AirLine> AirLines { get; set; }
        public DbSet<Transaction01> Transaction01s { get; set; }

        public DbSet<AircraftRoute> AirCarft_Routes { get; set; }

        public DbSet<Route> Routes { get; set; }

        public DbSet<Employee> Employees { get; set; }

    }
}
