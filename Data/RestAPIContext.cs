using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using RestAPIDemo.Models;

namespace RestAPIDemo.Data
{
    public class RestAPIContext : DbContext 
    {
        public RestAPIContext(DbContextOptions<RestAPIContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                 new Book
                 {
                     Id = 1,
                     Title = "Book1",
                     Author = "Author1",
                     YearPublished = 2020
                 },
                 new Book
                 {
                     Id = 2,
                     Title = "Book2",
                     Author = "Author2",
                     YearPublished = 2023
                 },
                 new Book
                 {
                     Id = 3,
                     Title = "Book3",
                     Author = "Author3",
                     YearPublished = 2024
                 },
                 new Book
                 {
                     Id = 4,
                     Title = "Book4",
                     Author = "Author4",
                     YearPublished = 2025
                 },
                 new Book
                 {
                     Id = 5,
                     Title = "Book5",
                     Author = "Author5",
                     YearPublished = 2019
                 }

            );
        }

        public DbSet<Book> Books { get; set; }

    }
}
