using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AutoWorkshopPro.Infrastructure.Persistence
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Define o banco SQLite explicitamente para a ferramenta de migração
            optionsBuilder.UseSqlite("Data Source=workshop.db");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}