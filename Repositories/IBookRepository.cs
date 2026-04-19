using BookShopApp.Models;
using System;
using System.Collections.Generic;

namespace BookShopApp.Repositories
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll();
        Book GetById(int id);
        void Add(Book book);
        void Update(Book book);
        void Delete(int id);
        IEnumerable<Book> Search(string title, string author, string genre);
        IEnumerable<Book> GetNewReleases(int days = 30);  // Новинки
        IEnumerable<Book> GetBestSellers(string period);  // period: 'day', 'week', 'month', 'year'
        IEnumerable<string> GetPopularAuthors(string period);
        IEnumerable<string> GetPopularGenres(string period);
        void SellBook(int bookId, int quantity);
        void WriteOffBook(int bookId, int quantity, string reason);
        void HoldBook(int bookId, int quantity, string customerName, DateTime? expiry);
    }
}
