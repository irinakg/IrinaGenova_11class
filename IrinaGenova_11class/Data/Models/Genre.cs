using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrinaGenova_11class.Data.Models
{
    public class Genre
    {
        [Key]
        public int GenreId { get; set; }
        [Required]
        [StringLength(20)]
        public string GenreName { get; set; }
        public List<Books> Books { get; set; }
    }
}
