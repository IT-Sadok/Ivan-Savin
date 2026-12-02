namespace LibraryManagementSystem.BooksRepository;
using LibraryManagementSystem.Book;
using LibraryManagementSystem.IBooksRepository;
using LibraryManagementSystem.Author;
using LibraryManagementSystem.Result;
public class BooksRepository : IBooksRepository
{
    private readonly Dictionary<int, Book> dictOfBooks = new();

    public BooksRepository()
    {
        
    }

    public bool AddBook(string name, Author author, int year, int id)
    {
        if (string.IsNullOrWhiteSpace(name) || author == null)
        {
            return false;
        }

        // перевірка наявності ключа ІД у дікшинарі перед вставкою
        if (dictOfBooks.ContainsKey(id))
        {
            return false;
        }

        Book newBook = new Book(name, author, year, id, Book.BookStatus.Available);

        return false;
    }
    
    public bool DeleteBookById(int id)
    {
        return dictOfBooks.Remove(id);
    }
    
    public List<Book> SearchBooksByAuthor(Author author)
    {
        // use instead     ArgumentNullException.ThrowIfNull(author);
        if (author == null) 
            throw new ArgumentException("argument author in SearchBookByAuthor method is null");

        return dictOfBooks.Values
            .Where(book => book.Author.AuthorId == author.AuthorId)
            .ToList();
    }
    
    public List<Book> SearchBooksByName(string name)
    {
        // possible null
        //Book? result = dictOfBooks.Values.FirstOrDefault(targetBook => targetBook.Name == name);
        
        return dictOfBooks.Values
            .Where(book => book.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    
    public List<Book> GetAllAvailableBooks()
    {
        return dictOfBooks.Values
            .Where(targetBook => targetBook.Status == Book.BookStatus.Available)
            .ToList();
    }
    
    public Result BorrowBook(int id)
    {   
        // find the book
        if (!dictOfBooks.TryGetValue(id, out Book? book))
        {
            // edge case if id doesn't exist
            return Result.Fail($"Book with id {id} was not found.");
        }

        // check the status
        if (book.Status == Book.BookStatus.NotAvailable)
        {
            return Result.Fail($"Book '{book.Name}' is already borrowed.");
        }

        // change the status
        book.SetStatus(Book.BookStatus.NotAvailable);
        return Result.Ok();
    } 
    
    public Result ReturnBook(int id)
    {
        if (!dictOfBooks.TryGetValue(id, out Book? book))
        {
            return Result.Fail($"Book with id {id} was not found.");
        }

        if (book.Status == Book.BookStatus.Available)
        {
            return Result.Fail($"This book with id {id} is already available.");
        }

        book.SetStatus(Book.BookStatus.Available);
        return Result.Ok();
    }
}