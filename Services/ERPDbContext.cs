using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MiniERP.Models;

namespace MiniERP.Services
{
    public class ERPDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=erp.db");
        }

        public DbSet<Articles> Articles { get; set; }
        public DbSet<Quotations> Quotations { get; set; }
        public DbSet<QuotationItems> QuotationItems { get; set; }

    }
}
