using BookShopApp.Models;
using BookShopApp.Repositories;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace BookShopApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IBookRepository _bookRepository;
        public ObservableCollection<Book> Books { get; set; }
        public ObservableCollection<Book> SearchResults { get; set; }
        public Book SelectedBook { get; set; }
        public string SearchTitle { get; set; }
        public string SearchAuthor { get; set; }
        public string SearchGenre { get; set; }
        public string Period { get; set; } = "month";

        public ICommand LoadBooksCommand { get; }
        public ICommand AddBookCommand { get; }
        public ICommand EditBookCommand { get; }
        public ICommand DeleteBookCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand SellBookCommand { get; }
        public ICommand WriteOffCommand { get; }
        public ICommand HoldCommand { get; }
        public ICommand LoadNewReleasesCommand { get; }
        public ICommand LoadBestSellersCommand { get; }
        public ICommand LoadPopularAuthorsCommand { get; }
        public ICommand LoadPopularGenresCommand { get; }

        public MainViewModel()
        {
            _bookRepository = new BookRepository();
            Books = new ObservableCollection<Book>();
            SearchResults = new ObservableCollection<Book>();
            LoadBooksCommand = new RelayCommand(LoadBooks);
            AddBookCommand = new RelayCommand(AddBook);
            EditBookCommand = new RelayCommand(EditBook, () => SelectedBook != null);
            DeleteBookCommand = new RelayCommand(DeleteBook, () => SelectedBook != null);
            SearchCommand = new RelayCommand(Search);
            SellBookCommand = new RelayCommand(SellBook, () => SelectedBook != null);
            WriteOffCommand = new RelayCommand(WriteOffBook, () => SelectedBook != null);
            HoldCommand = new RelayCommand(HoldBook, () => SelectedBook != null);
            LoadNewReleasesCommand = new RelayCommand(LoadNewReleases);
            LoadBestSellersCommand = new RelayCommand(LoadBestSellers);
            LoadPopularAuthorsCommand = new RelayCommand(LoadPopularAuthors);
            LoadPopularGenresCommand = new RelayCommand(LoadPopularGenres);
            LoadBooks();
        }

        private void LoadBooks()
        {
            Books.Clear();
            foreach (var book in _bookRepository.GetAll())
                Books.Add(book);
        }

        private void AddBook()
        {
            // Логика для добавления (можно открыть диалог)
            var newBook = new Book { Title = "Новая книга", Author = "Автор", Publisher = "Издательство", Pages = 100, Genre = "Жанр", Year = 2023, CostPrice = 100, SalePrice = 150, Quantity = 1 };
            _bookRepository.Add(newBook);
            LoadBooks();
        }

        private void EditBook()
        {
            _bookRepository.Update(SelectedBook);
            LoadBooks();
        }

        private void DeleteBook()
        {
            _bookRepository.Delete(SelectedBook.Id);
            LoadBooks();
        }

        private void Search()
        {
            SearchResults.Clear();
            foreach (var book in _bookRepository.Search(SearchTitle, SearchAuthor, SearchGenre))
                SearchResults.Add(book);
        }

        private void SellBook() => _bookRepository.SellBook(SelectedBook.Id, 1); // Пример: продажа 1 шт

        private void WriteOffBook() => _bookRepository.WriteOffBook(SelectedBook.Id, 1, "Повреждение"); // Пример причины списания

        private void HoldBook() => _bookRepository.HoldBook(SelectedBook.Id, 1, "Клиент", DateTime.Now.AddDays(7)); // Пример резерва на 7 дней

        private void LoadNewReleases()
        {
            SearchResults.Clear();
            foreach (var book in _bookRepository.GetNewReleases())
                SearchResults.Add(book);
        }

        private void LoadBestSellers()
        {
            SearchResults.Clear();
            foreach (var book in _bookRepository.GetBestSellers(Period.ToLower()))
                SearchResults.Add(book);
        }

        private void LoadPopularAuthors()
        {
            var authors = _bookRepository.GetPopularAuthors(Period.ToLower());
            System.Windows.MessageBox.Show("Популярные авторы: " + string.Join(", ", authors));
        }

        private void LoadPopularGenres()
        {
            var genres = _bookRepository.GetPopularGenres(Period.ToLower());
            System.Windows.MessageBox.Show("Популярные жанры: " + string.Join(", ", genres));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
