namespace LibraryManagementSystem.LibraryManager;
using LibraryManagementSystem.IBooksRepository;
using LibraryManagementSystem.IFileManager;

public class LibraryManager
{
    private readonly IBooksRepository _booksRepository;
    private readonly IFileManager _fileManager;

    public LibraryManager(IBooksRepository booksRepository, IFileManager fileManager)
    {
        _booksRepository = booksRepository;
        _fileManager = fileManager;
    }
}
