using System.Collections.Generic;
using System.IO;
using System.Printing;
using System.Text;

namespace BookTracker.Model
{
    public class LibraryModel
    {
        private List<Book> _books;
        public List<Book> Books => _books;

        public LibraryModel()
        {
            _books = new List<Book>();
            LoadBooks("Model/books.txt");
        }
        private void LoadBooks(string p)
        {
            string[] lines = File.ReadAllLines(p, Encoding.UTF8);
            foreach (var item in lines)
            {
                string[] parts = item.Split(';');
                string title = parts[0];
                string author = parts[1];
                string genre = parts[2];
                int year = int.Parse(parts[3]);
                bool isread = bool.Parse(parts[4]);

                Book nb = new Book(title, author, genre, year, isread);
                _books.Add(nb);
            }
        }
    }
}
