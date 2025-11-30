using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Olteanu_Carla_Antonia_Lab2_MPA.Models
{
    public class Author
    {
        public int ID { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        // Navigation property către Books
        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
