using CommunityToolkit.Mvvm.Input;
using BookTracker.ViewModel;

namespace BookTracker.Model
{
    public class Book : ViewModelBase
    {
        private string _title = string.Empty;
        private string _author =string.Empty;
        private string _genre;
        private int _year;
        private bool _isRead;

        public string Title {
            get { return _title; }
            set
            {
                if(_title != value)
                {
                    _title = value;
                    OnPropertyChanged(nameof(Title));
                }
            }
        }
        public string Author {
            get { return _author; }
            set
            {
                if(_author != value)
                {
                    _author = value;
                    OnPropertyChanged(nameof(Author));
                }
            }
        }
        public string Genre {
            get { return _genre; }
            set
            {
                if(_genre != value)
                {
                    _genre = value;
                    OnPropertyChanged(nameof(Genre));
                }
            }
        }
        public int Year {
            get=> _year; 
            set
            {
                if(_year != value)
                {
                    _year = value;
                    OnPropertyChanged(nameof(Year));
                }
            }
        }
        public bool IsRead {
            get { return _isRead; }
            set
            {
                if(_isRead != value)
                {
                    _isRead = value;
                    OnPropertyChanged(nameof(IsRead));
                }
            }
        }
        public Book(string t, string a, string g, int y, bool i)
        {
            this.Title = t;
            this.Author = a;
            this.Genre = g;
            this.Year = y;
            this.IsRead = i;
        }

    }
}
