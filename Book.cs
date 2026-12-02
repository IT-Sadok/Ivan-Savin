namespace LibraryManagementSystem.Book;
using LibraryManagementSystem.Author;

public class Book
{
    public enum BookStatus
    {
        Available,
        NotAvailable
    };

    public Book() {}
    public Book(string name, Author author, int year, int id, BookStatus status)
    {
        Name = name;
        Author = author;
        Year = year;
        Id = id;
        Status = status;
    }

    public string Name { get; private set; } = String.Empty;
    public Author Author { get; private set; } = null!;
    public int Year {get; private set;}
    public int Id {get; private set;}
    public BookStatus Status { get; private set; }

    public void SetStatus()
    {
        
    }
} 