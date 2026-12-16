using System;
using System.Collections.Generic;
using System.Text;

using EFcore04.Data;
using EFcore04.Models;
using Microsoft.EntityFrameworkCore;

namespace EFcore04.Services;

public class LibraryService
{
    private readonly AppDbContext _context;
    public LibraryService(AppDbContext context)
    {
        _context = context;
    }

    public void AddLibrary(string name, string location)
    {
        var library = new Library
        {
            Name = name,
            Location = location
        };
        _context.Libraries.Add(library);
        _context.SaveChanges();
    }
    public void AddBook(string title, string author, int libraryId)
    {
        var book = new Book
        {
            Title = title,
            Author = author,
            LibraryId = libraryId
        };
        _context.Books.Add(book);
        _context.SaveChanges();
    }

    //
    public List<Library> GetLibraries()
    {
        return _context.Libraries.ToList();
    }
    public List<Book> GetBooks()
    {
        return _context.Books
            .Include(b => b.Library)
            .ToList();
    }

    public List<ArchivedBook> GetArchivedBooks()
    {
        return _context.ArchivedBooks
            .OrderByDescending(b => b.DeletedAt)
            .ToList();
    }



    public List<Book> GetBooksByLibrary(int libraryId)
    {
        return _context.Books
            .Include(b => b.Library)
            .Where(b => b.LibraryId == libraryId)
            .ToList();
    }

    public bool BorrowBook(int bookId)
    {
        var book = _context.Books.Find(bookId);
        if (book == null || !book.IsAvailable)
            return false;

        book.IsAvailable = false;
        _context.SaveChanges();
        return true;
    }


    public bool ReturnBook(int bookId)
    {
        var book = _context.Books.Find(bookId);
        if (book == null || book.IsAvailable)
            return false;

        book.IsAvailable = true;
        _context.SaveChanges();
        return true;
    }

    public bool DeleteLibrary(int libraryId)
    {
        var library = _context.Libraries
            .Include(l => l.Books)
            .FirstOrDefault(l => l.Id == libraryId);
        if (library == null)
            return false;

        // не дозволяємо видаляти бібліотеку,
        // якщо в ній є видані книги.
        if (library.Books.Any(b => !b.IsAvailable))
            return false;

        // архівуємо всі книги перед видаленням бібліотеки.
        foreach (var book in library.Books)
        { ArchiveBook(book); }
        _context.Libraries.Remove(library);
        _context.SaveChanges();

        return true;
    }

    private void ArchiveBook(Book book)
    {
        var archivedBook = new ArchivedBook
        {
            OriginalBookId = book.Id,
            Title = book.Title,
            Author = book.Author,
            LibraryName = book.Library.Name,
            WasAvailable = book.IsAvailable,
            DeletedAt = DateTime.Now
        };
        _context.ArchivedBooks.Add(archivedBook);
    }

    public bool DeleteBook(int bookId)
    {
        var book = _context.Books
            .Include(b => b.Library)
            .FirstOrDefault(b => b.Id == bookId);
        if (book == null)
            return false;

        ArchiveBook(book);
        _context.Books.Remove(book);
        _context.SaveChanges();
        return true;
    }

}




