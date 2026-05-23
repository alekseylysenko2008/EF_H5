using EF_H4.Models;

namespace EF_C6
{
    public class Program
    {
        static void Main(string[] args)
        {
            var db = new LibraryService(new LibraryContext());
            db.CreateLibrary(new Library { Name = "Central Library", Address = "London" });
            db.CreateLibrary(new Library { Name = "City Library", Address = "New York" });
            db.CreateBook(new Book { Title = "Harry Potter and the Philosopher's Stone", Author = "J.K. Rowling", Year = 1997, Available = true });
            db.CreateBook(new Book { Title = "The Lord of the Rings", Author = "J.R.R. Tolkien", Year = 1954, Available = true });
            db.CreateBook(new Book { Title = "Murder on the Orient Express", Author = "Agatha Christie", Year = 1934, Available = true });
            db.CreateBook(new Book { Title = "Death on the Nile", Author = "Agatha Christie", Year = 1937, Available = true });
            db.CreateBook(new Book { Title = "Harry Potter and the Chamber of Secrets", Author = "J.K. Rowling", Year = 1998, Available = true });
            db.IssueBook(1, "John");
            db.IssueBook(2, "Anna");
            db.IssueBook(3, "John");
            db.IssueBook(1, "Mike");
            db.IssueBook(3, "Kate");
            db.IssueBook(3, "Alex");

            db.ReturnBook(2);

            Console.WriteLine("1. Search books");
            var searchBooks = db.SearchBooks("Harry");
            foreach (var book in searchBooks)
            {
                Console.WriteLine($"{book.Title} - {book.Author}");
            }

            Console.WriteLine();
            Console.WriteLine("2. Available books");
            var availableBooks = db.GetAvailableBooks();
            foreach (var book in availableBooks)
            {
                Console.WriteLine($"{book.Title} - Available");
            }
            Console.WriteLine();

            Console.WriteLine("3. Books by reader");
            var readerBooks = db.GetBooksByReader("John");
            foreach (var issue in readerBooks)
            {
                Console.WriteLine(
                    $"{issue.Book.Title} | " +
                    $"Issue date: {issue.IssueDate} | " +
                    $"Return date: {issue.ReturnDate}");
            }
            Console.WriteLine();

            Console.WriteLine("4. Popular books");
            var popularBooks = db.GetPopularBooks();
            foreach (var book in popularBooks)
            {
                Console.WriteLine(
                    $"{book.Title} | Issues count: {book.Count}");
            }
            Console.WriteLine();

            Console.WriteLine("5. Books issued last month");
            var lastMonthBooks = db.GetBooksIssuedLastMonth();
            foreach (var issue in lastMonthBooks)
            {
                Console.WriteLine(
                    $"{issue.Book.Title} | " +
                    $"{issue.ReaderName} | " +
                    $"{issue.IssueDate}");
            }
            Console.WriteLine();

            Console.WriteLine("6. Books issued this year");
            int countThisYear = db.GetBooksCountByYear(2026);
            Console.WriteLine($"Books issued in 2026: {countThisYear}");
            Console.WriteLine();

            Console.WriteLine("7. Popular authors");
            var popularAuthors = db.GetPopularAuthors();
            foreach (var author in popularAuthors)
            {
                Console.WriteLine(
                    $"{author.Author} | " +
                    $"Issues count: {author.Count}");
            }
            Console.WriteLine();

            Console.WriteLine("8. Most popular book of each author");
            var topBooks = db.GetTopBookPerAuthor();
            foreach (var book in topBooks)
            {
                Console.WriteLine(
                    $"{book.Author} | " +
                    $"{book.Title} | " +
                    $"Issues count: {book.Count}");
            }
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}