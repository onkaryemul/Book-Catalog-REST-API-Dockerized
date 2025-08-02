using Microsoft.Data.SqlClient;
using BookCatalogRestAPI.Models;
using BookCatalogRestAPI.Interfaces;

namespace BookCatalogRestAPI.Services
{
    public class BookService : IBookService
    {
        private readonly string? _connectionString;

        public BookService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            EnsureDatabaseAndTableExist(configuration);
        }

        private void EnsureDatabaseAndTableExist(IConfiguration configuration)
        {
            // Extract the database name from the connection string
            var builder = new SqlConnectionStringBuilder(configuration.GetConnectionString("DefaultConnection"));
            string databaseName = builder.InitialCatalog;

            // Connection string to master database to create the target database if not exists
            var masterConnectionStringBuilder = new SqlConnectionStringBuilder(builder.ConnectionString)
            {
                InitialCatalog = "master"
            };
            string masterConnectionString = masterConnectionStringBuilder.ConnectionString;

            // Step 1: Create Database if not exists
            using (var connection = new SqlConnection(masterConnectionString))
            {
                connection.Open();

                // Check if the database exists
                var checkDbCommand = new SqlCommand(
                    $"IF DB_ID(N'{databaseName}') IS NULL CREATE DATABASE [{databaseName}];",
                    connection);
                checkDbCommand.ExecuteNonQuery();
            }

            // Step 2: Create Table if not exists
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                var checkTableCommand = new SqlCommand(@"
                        IF OBJECT_ID('dbo.Books', 'U') IS NULL
                        BEGIN
                            CREATE TABLE dbo.Books (
                                Id INT PRIMARY KEY IDENTITY(1,1),
                                Title NVARCHAR(100) NOT NULL,
                                Author NVARCHAR(100) NOT NULL,
                                Year INT NOT NULL
                            )
                        END", connection);

                checkTableCommand.ExecuteNonQuery();
            }
        }

        public IEnumerable<Book> GetAllBooks()
        {
            var books = new List<Book>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT Id, Title, Author, Year FROM Books", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(new Book
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Author = reader.GetString(2),
                            Year = reader.GetInt32(3)
                        });
                    }
                }
            }

            return books;
        }

        public Book GetBookById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT Id, Title, Author, Year FROM Books WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Book
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Author = reader.GetString(2),
                            Year = reader.GetInt32(3)
                        };
                    }
                }
            }

            return null;
        }

        public void AddBook(Book book)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("INSERT INTO Books (Title, Author, Year) OUTPUT INSERTED.Id VALUES (@Title, @Author, @Year)", connection);

                command.Parameters.AddWithValue("@Title", book.Title);
                command.Parameters.AddWithValue("@Author", book.Author);
                command.Parameters.AddWithValue("@Year", book.Year);

                // Fetch newly generated ID
                book.Id = (int)command.ExecuteScalar();
            }
        }

        public void UpdateBook(int id, Book book)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("UPDATE Books SET Title = @Title, Author = @Author, Year = @Year WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@Title", book.Title);
                command.Parameters.AddWithValue("@Author", book.Author);
                command.Parameters.AddWithValue("@Year", book.Year);

                command.ExecuteNonQuery();
            }
        }

        public void DeleteBook(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Books WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);

                command.ExecuteNonQuery();
            }
        }
    }
}