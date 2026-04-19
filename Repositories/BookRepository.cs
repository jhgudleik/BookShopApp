using BookShopApp.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace BookShopApp.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly string _connectionString =
            @"Server=LAPTOP-B72E3NHP\SQLEXPRESS; Database=BookShop_DB; Integrated Security=True; TrustServerCertificate=True;";

        public IEnumerable<Book> GetAll()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query<Book>("SELECT * FROM Books");
            }
        }

        public Book GetById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.QueryFirstOrDefault<Book>("SELECT * FROM Books WHERE Id = @Id", new { Id = id });
            }
        }

        public void Add(Book book)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(
                    "INSERT INTO Books (Title, Author, Publisher, Pages, Genre, Year, CostPrice, SalePrice, Quantity) " +
                    "VALUES (@Title, @Author, @Publisher, @Pages, @Genre, @Year, @CostPrice, @SalePrice, @Quantity)",
                    book);
            }
        }

        public void Update(Book book)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(
                    "UPDATE Books SET Title=@Title, Author=@Author, Publisher=@Publisher, Pages=@Pages, Genre=@Genre, " +
                    "Year=@Year, CostPrice=@CostPrice, SalePrice=@SalePrice, Quantity=@Quantity WHERE Id=@Id",
                    book);
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute("DELETE FROM Books WHERE Id = @Id", new { Id = id });
            }
        }

        public IEnumerable<Book> Search(string title, string author, string genre)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var query = "SELECT * FROM Books WHERE 1=1";
                var parameters = new DynamicParameters();

                if (!string.IsNullOrEmpty(title))
                {
                    query += " AND Title LIKE @Title";
                    parameters.Add("Title", $"%{title}%");
                }

                if (!string.IsNullOrEmpty(author))
                {
                    query += " AND Author LIKE @Author";
                    parameters.Add("Author", $"%{author}%");
                }

                if (!string.IsNullOrEmpty(genre))
                {
                    query += " AND Genre LIKE @Genre";
                    parameters.Add("Genre", $"%{genre}%");
                }

                return connection.Query<Book>(query, parameters);
            }
        }

        public IEnumerable<Book> GetNewReleases(int days = 30)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query<Book>(
                    "SELECT * FROM Books WHERE Year >= YEAR(GETDATE()) - @Days",
                    new { Days = days });
            }
        }

        private string BuildDateFilter(string period)
        {
            if (period == "day")
                return "SaleDate >= DATEADD(DAY, -1, GETDATE())";

            if (period == "week")
                return "SaleDate >= DATEADD(WEEK, -1, GETDATE())";

            if (period == "month")
                return "SaleDate >= DATEADD(MONTH, -1, GETDATE())";

            if (period == "year")
                return "SaleDate >= DATEADD(YEAR, -1, GETDATE())";

            return "1=1";
        }

        public IEnumerable<Book> GetBestSellers(string period)
        {
            var dateFilter = BuildDateFilter(period);

            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query<Book>($@"
                    SELECT b.*, SUM(s.Quantity) as SoldQuantity
                    FROM Books b
                    JOIN Sales s ON b.Id = s.BookId
                    WHERE {dateFilter}
                    GROUP BY b.Id, b.Title, b.Author, b.Publisher, b.Pages, b.Genre, 
                             b.Year, b.CostPrice, b.SalePrice, b.Quantity
                    ORDER BY SoldQuantity DESC");
            }
        }

        public IEnumerable<string> GetPopularAuthors(string period)
        {
            var dateFilter = BuildDateFilter(period);

            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query<string>($@"
                    SELECT b.Author, SUM(s.Quantity) as TotalSold
                    FROM Books b
                    JOIN Sales s ON b.Id = s.BookId
                    WHERE {dateFilter}
                    GROUP BY b.Author
                    ORDER BY TotalSold DESC");
            }
        }

        public IEnumerable<string> GetPopularGenres(string period)
        {
            var dateFilter = BuildDateFilter(period);

            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query<string>($@"
                    SELECT b.Genre, SUM(s.Quantity) as TotalSold
                    FROM Books b
                    JOIN Sales s ON b.Id = s.BookId
                    WHERE {dateFilter}
                    GROUP BY b.Genre
                    ORDER BY TotalSold DESC");
            }
        }

        public void SellBook(int bookId, int quantity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var book = GetById(bookId);

                if (book != null && book.Quantity >= quantity)
                {
                    connection.Execute(
                        "UPDATE Books SET Quantity = Quantity - @Quantity WHERE Id = @Id",
                        new { Quantity = quantity, Id = bookId });

                    connection.Execute(
                        "INSERT INTO Sales (BookId, Quantity, TotalPrice) VALUES (@BookId, @Quantity, @TotalPrice)",
                        new { BookId = bookId, Quantity = quantity, TotalPrice = quantity * book.SalePrice });
                }
            }
        }

        public void WriteOffBook(int bookId, int quantity, string reason)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var book = GetById(bookId);

                if (book != null && book.Quantity >= quantity)
                {
                    connection.Execute(
                        "UPDATE Books SET Quantity = Quantity - @Quantity WHERE Id = @Id",
                        new { Quantity = quantity, Id = bookId });

                    connection.Execute(
                        "INSERT INTO WriteOffs (BookId, Quantity, Reason) VALUES (@BookId, @Quantity, @Reason)",
                        new { BookId = bookId, Quantity = quantity, Reason = reason });
                }
            }
        }

        public void HoldBook(int bookId, int quantity, string customerName, DateTime? expiry)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(
                    "INSERT INTO Holds (BookId, Quantity, CustomerName, ExpiryDate) " +
                    "VALUES (@BookId, @Quantity, @CustomerName, @ExpiryDate)",
                    new { BookId = bookId, Quantity = quantity, CustomerName = customerName, ExpiryDate = expiry });
            }
        }
    }
}
