using EF_H4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


public class LibraryService
{
    private readonly LibraryContext _context;
    public void CreateLibrary(Library library)
    {
        _context.Database.ExecuteSqlRaw(@"
    INSERT INTO Libraries (Name, Address)
    VALUES ({0}, {1})",
        library.Name,
        library.Address);
    }
    public void CreateBook(Book book)
    {
        _context.Database.ExecuteSqlRaw(@"
    INSERT INTO Books
    (Title, Author, Year, Available)
    VALUES
    ({0}, {1}, {2}, {3})",
        book.Title,
        book.Author,
        book.Year,
        book.Available);
    }
    public LibraryService(LibraryContext context)
    {
        _context = context;
    }
    public void IssueBook(int bookId, string readerName)
    {
        _context.Database.ExecuteSqlRaw(@"
    INSERT INTO BookIssues
    (BookId, ReaderName, IssueDate)
    VALUES
    ({0}, {1}, GETDATE())",
        bookId, readerName);

        _context.Database.ExecuteSqlRaw(@"
    UPDATE Books
    SET Available = 0
    WHERE BookId = {0}",
        bookId);
    }
    public void ReturnBook(int bookId)
    {
        _context.Database.ExecuteSqlRaw(@"
    UPDATE BookIssues
    SET ReturnDate = GETDATE()
    WHERE BookId = {0}
    AND ReturnDate IS NULL",
        bookId);

        _context.Database.ExecuteSqlRaw(@"
    UPDATE Books
    SET Available = 1
    WHERE BookId = {0}",
        bookId);
    }
    public List<Book> SearchBooks(string text)
    {
        return _context.Books
            .FromSqlRaw(@"
        SELECT *
        FROM Books
        WHERE Title LIKE {0}
        OR Author LIKE {0}",
            "%" + text + "%")
            .ToList();
    }
    public List<Book> GetAvailableBooks()
    {
        return _context.Books
            .FromSqlRaw(@"
        SELECT *
        FROM Books
        WHERE Available = 1")
            .ToList();
    }
    public List<BookIssue> GetBooksByReader(string readerName)
    {
        return _context.BookIssues
            .FromSqlRaw(@"
        SELECT *
        FROM BookIssues
        WHERE ReaderName = {0}",
            readerName)
            .Include(i => i.Book)
            .ToList();
    }
    public List<PopularBook> GetPopularBooks()
    {
        return _context.BookIssues
            .Include(i => i.Book)
            .GroupBy(i => i.Book.Title)
            .Select(g => new PopularBook
            {
                Title = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToList();
    }
    public List<BookIssue> GetBooksIssuedLastMonth()
    {
        DateTime lastMonth = DateTime.Now.AddMonths(-1);

        return _context.BookIssues
            .Include(i => i.Book)
            .Where(i => i.IssueDate >= lastMonth)
            .ToList();
    }
    public int GetBooksCountByYear(int year)
    {
        return _context.BookIssues
            .Count(i => i.IssueDate.Year == year);
    }
    public List<PopularAuthor> GetPopularAuthors()
    {
        return _context.BookIssues
            .Include(i => i.Book)
            .GroupBy(i => i.Book.Author)
            .Select(g => new PopularAuthor
            {
                Author = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToList();
    }
    public List<TopBookAuthor> GetTopBookPerAuthor()
    {
        return _context.BookIssues
            .Include(i => i.Book)
            .AsEnumerable()
            .GroupBy(i => i.Book.Author)
            .Select(g =>
            {
                var topBook = g.GroupBy(x => x.Book.Title)
                    .Select(x => new
                    {
                        Title = x.Key,
                        Count = x.Count()
                    })
                    .OrderByDescending(x => x.Count)
                    .First();

                return new TopBookAuthor
                {
                    Author = g.Key,
                    Title = topBook.Title,
                    Count = topBook.Count
                };
            })
            .ToList();
    }
}