using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Olteanu_Carla_Antonia_Lab2_MPA.Models
{
    public class Book
    {
        public int ID { get; set; }
        public string Title { get; set; } = null!;

        [Display(Name = "Author")]
        public int? AuthorID { get; set; }
        public Author? Author { get; set; } = null!;

        public decimal Price { get; set; }

        public int? GenreID { get; set; }
        public Genre? Genre { get; set; }

        public ICollection<Order>? Orders { get; set; }
    }
}
