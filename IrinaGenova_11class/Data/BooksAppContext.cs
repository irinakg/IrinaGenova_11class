using IrinaGenova_11class.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrinaGenova_11class.Data
{
    public class BooksAppContext:DbContext
    {
        public DbSet<Books> Books{ get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Users> Users { get; set; }
        public BooksAppContext()
        {

        }
        public BooksAppContext(DbContextOptions options) : base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(Configuration.ConnectionString);
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>().HasMany(u => u.Books);
            modelBuilder.Entity<Books>().HasOne(g=> g.Genre);
            modelBuilder.Entity<Genre>().HasMany(u => u.Books);

        }


    }
}

