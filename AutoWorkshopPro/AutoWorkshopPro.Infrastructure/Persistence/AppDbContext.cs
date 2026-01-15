using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Microsoft.EntityFrameworkCore; // <--- OBRIGATÓRIO PARA O DbContext FUNCIONAR
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Common;

namespace AutoWorkshopPro.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Part> Parts { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<WorkOrderPart> WorkOrderParts { get; set; }
        public DbSet<WorkOrderService> WorkOrderServices { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=workshop.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Client>()
                .HasMany(c => c.Vehicles)
                .WithOne(v => v.Client)
                .HasForeignKey(v => v.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkOrderPart>()
                .HasOne(wp => wp.WorkOrder)
                .WithMany(w => w.Parts)
                .HasForeignKey(wp => wp.WorkOrderId);

            modelBuilder.Entity<WorkOrderService>()
                .HasOne(ws => ws.WorkOrder)
                .WithMany(w => w.Services)
                .HasForeignKey(ws => ws.WorkOrderId);

            modelBuilder.Entity<Part>().Property(p => p.CostPrice).HasConversion<double>();
            modelBuilder.Entity<Part>().Property(p => p.SellPrice).HasConversion<double>();
            modelBuilder.Entity<WorkOrder>().Property(w => w.TotalAmount).HasConversion<double>();
        }
    }
}