using Olteanu_Carla_Antonia_Lab2_MPA.Models;
using Microsoft.EntityFrameworkCore;
using Olteanu_Carla_Antonia_Lab2_MPA.Models;

namespace Olteanu_Carla_Antonia_Lab2_MPA.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new LibraryContext(
                serviceProvider.GetRequiredService<DbContextOptions<LibraryContext>>()))
            {
                // Dacă există deja cărți în BD, nu mai seed-uim
                if (context.Book.Any())
                {
                    return; // BD a fost creată anterior
                }

                // 1. GENRES
                var genres = new Genre[]
                {
                    new Genre { Name = "Roman" },
                    new Genre { Name = "Nuvela" },
                    new Genre { Name = "Poezie" }
                };

                context.Genre.AddRange(genres);
                context.SaveChanges();   // ca să primească ID-uri

                // 2. AUTHORS
                var authors = new Author[]
                {
                    new Author { FirstName = "Mihail",  LastName = "Sadoveanu"  },
                    new Author { FirstName = "George",  LastName = "Calinescu" },
                    new Author { FirstName = "Mircea",  LastName = "Eliade"    }
                };

                context.Author.AddRange(authors);
                context.SaveChanges();   // ca să primească ID-uri

                // 3. BOOKS – folosim AuthorID și GenreID (nu string Author)
                var books = new Book[]
                {
                    new Book
                    {
                        Title = "Baltagul",
                        Price = Decimal.Parse("22"),
                        GenreID = genres[0].ID,      // Roman
                        AuthorID = authors[0].ID     // Mihail Sadoveanu
                    },
                    new Book
                    {
                        Title = "Enigma Otiliei",
                        Price = Decimal.Parse("18"),
                        GenreID = genres[0].ID,      // Roman
                        AuthorID = authors[1].ID     // George Calinescu
                    },
                    new Book
                    {
                        Title = "Maytrei",
                        Price = Decimal.Parse("27"),
                        GenreID = genres[0].ID,      // Roman
                        AuthorID = authors[2].ID     // Mircea Eliade
                    }
                };

                context.Book.AddRange(books);

                // 4. CUSTOMERS (rămân ca înainte, doar am corectat data)
                context.Customer.AddRange(
                    new Customer
                    {
                        Name = "Popescu Marcela",
                        Adress = "Str. Plopilor, nr. 24",
                        BirthDate = DateTime.Parse("1979-09-01")
                    },
                    new Customer
                    {
                        Name = "Mihailescu Cornel",
                        Adress = "Str. Bucuresti, nr. 45,  ap. 2",
                        BirthDate = DateTime.Parse("1969-07-08")
                    }
                );


                context.SaveChanges();
            }
        }
    }
}