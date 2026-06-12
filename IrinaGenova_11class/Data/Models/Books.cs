using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrinaGenova_11class.Data.Models
{
    public class Books
    {

        [Key]
        public int BookId { get; set; }
        [Required, StringLength(20)]
        public string BookName { get; set; }
        [Required, StringLength(20)]
        public string bookAuthor { get; set; }
        [Required, StringLength(20)]
        public string Publisher { get; set; }
        public Genre Genre { get; set; }
    }
}
