using Auth.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auth.Domain.Data
{
    public partial class ApplicationDbContext : DbContext
    {
        public virtual DbSet<User> Users { get; set; } = null;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : 
            base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
