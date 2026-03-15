using BookOrganizer.Api.Data;
using BookOrganizer.Api.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookOrganizerAPI.Test
{
    public class AudiobookOrganizerEntityService
    {
        private readonly AudiobookOrganizerContext _context;

        public AudiobookOrganizerEntityService(AudiobookOrganizerContext context)
        {
            _context = context;
        }

        public IEnumerable<Book> GetBooksWithName(string title)
        {
            return _context.Books.Where(e=>e.Title == title).ToList();
        }
    }
}
