using BookTracker.Model;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using System.Reflection.Metadata.Ecma335;

namespace BookTracker.ViewModel
{
    public class LibraryViewModel : ViewModelBase
    {
        private LibraryModel _model;
        private ObservableCollection<Book> _books;
        public ObservableCollection<Book> Books {
            get => _books;
            set { if(_books != value) { _books = value; OnPropertyChanged(nameof(Books)); } }
        }
        public ObservableCollection<string> Genres { get; set; }
        private string _selectedGenre;
        public string SelectedGenre { get => _selectedGenre; set { if (_selectedGenre != value) { _selectedGenre = value; OnPropertyChanged(nameof(SelectedGenre)); FilterBooks(); } } }
        public RelayCommand ClearFilterCommand { get; set; }

        private int _readCount;
        public int ReadCount {
            get => _readCount;
            set
            {
                if(_readCount != value)
                {
                    _readCount = value;
                    OnPropertyChanged(nameof(ReadCount));
                }
            } 
        }
        public LibraryViewModel(LibraryModel model)
        {
            _model = model;
            Books = new ObservableCollection<Book>(_model.Books);
            Genres = new ObservableCollection<string>();
            Genres.Add("Összes");
            Genres.Add("Fantasy");
            Genres.Add("Sci-Fi");
            Genres.Add("Mystery");
            Genres.Add("Thriller");
            Genres.Add("Romance");

            ClearFilterCommand = new RelayCommand(() =>
            {
                SelectedGenre = "Összes";
            });
            foreach (var item in _books)
            {
                item.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(Book.IsRead))
                    {
                        UpdateReadCount();
                    }
                };
            }
            UpdateReadCount();
        }
        private void FilterBooks()
        {
            if(SelectedGenre == "Összes")
            {
                Books = new ObservableCollection<Book>(_model.Books);
            }
            else
            {
                Books = new ObservableCollection<Book>(_model.Books.Where(b=>b.Genre == SelectedGenre));

            }

        }
        private void UpdateReadCount()
        {
            ReadCount = _model.Books.Count(b => b.IsRead);
        }
    }
}
