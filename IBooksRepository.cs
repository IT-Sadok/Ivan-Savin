namespace LibraryManagementSystem.IBooksRepository;
using LibraryManagementSystem.Book;
using LibraryManagementSystem.Author;
using LibraryManagementSystem.Result;

public interface IBooksRepository 
{
    public bool AddBook(string name, Author author, int year, int id);
    public bool DeleteBookById(int id);
    public Book? SearchBooksByAuthor(Author author);
    public Book? SearchBooksByName(string name);
    public List<Book> GetAllAvailableBooks();
    public Result BorrowBook(int id); // зайнята
    public Result ReturnBook(int id); // доступна
}