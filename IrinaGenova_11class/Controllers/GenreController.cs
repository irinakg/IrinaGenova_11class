using IrinaGenova_11class.Data;
using IrinaGenova_11class.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrinaGenova_11class.Controllers
{
    public class GenreController
    {

        private BooksAppContext context;
        public GenreController(BooksAppContext _context)
        {
            context = _context;
        }
        public List<Genre> GetAll()
        {
            return context.Genres.ToList();
        }
        public Genre GetById(int id)
        {
            return context.Genres.Find(id);
        }
        public void Add(Genre genre)
        {
            context.Genres.Add(genre);
            context.SaveChanges();
        }
        public void Update(Genre newGenre)
        {
            var currentGenre = context.Genres.Find(newGenre.GenreId);
            if (currentGenre != null)
            {
                context.Entry(currentGenre).CurrentValues.SetValues(newGenre);
            }
        }
        public void Delete(int id)
        {
            var genre = context.Genres.Find(id);
            if (genre != null)
            {
                context.Genres.Remove(genre);
                context.SaveChanges();
            }
        }
    }
}

