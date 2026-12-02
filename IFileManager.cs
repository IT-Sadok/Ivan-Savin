namespace LibraryManagementSystem.IFileManager;
using LibraryManagementSystem.Book;

public interface IFileManager
{
    bool SaveToFile(List<Book> books);
    bool LoadFromFile(List<Book> books);
}