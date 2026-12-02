namespace LibraryManagementSystem.Author;

public class Author
{
    public Author() {}
    public Author(int authorId, string name, string surname)
    {
        AuthorId = authorId;
        Name = name;
        Surname = surname;
    }
    public int AuthorId {get; private set;}
    public string Name { get; private set;} = String.Empty;
    public string Surname {get; private set;} = String.Empty;
}
