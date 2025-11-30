using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Olteanu_Carla_Antonia_Lab2_MPA.Models;

namespace Olteanu_Carla_Antonia_Lab2_MPA.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext (DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public DbSet<Olteanu_Carla_Antonia_Lab2_MPA.Models.Book> Book { get; set; } = default!;
        public DbSet<Olteanu_Carla_Antonia_Lab2_MPA.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Olteanu_Carla_Antonia_Lab2_MPA.Models.Genre> Genre { get; set; } = default!;
        public DbSet<Olteanu_Carla_Antonia_Lab2_MPA.Models.Author> Author { get; set; } = default!;
        public DbSet<Olteanu_Carla_Antonia_Lab2_MPA.Models.Order> Order { get; set; } = default!;
    }
}
